using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Combat
{
  /// <summary>
  /// Evaluates idle drafted hunters and assigns attacks on valid wild prey within
  /// equipped weapon range and line of sight.
  /// </summary>
  public static class DraftedHuntEvaluator
  {
    private static readonly List<int> _pawnIdBuffer = new List<int>(16);

    /// <summary>
    /// Scans all Drafted Hunt enabled pawns on <paramref name="map"/> and assigns
    /// targets to idle pawns. Performs zero allocations when no pawns are enabled.
    /// </summary>
    /// <param name="map">Active map.</param>
    /// <param name="tracker">Per-map tracker.</param>
    public static void EvaluateMap(Map map, DraftedHuntTracker tracker)
    {
      if (!AllowToolMod.SettingsData.EnableDraftedHunt || tracker.Count == 0)
      {
        return;
      }

      tracker.CopyIdsTo(_pawnIdBuffer);
      IReadOnlyList<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;

      for (int i = 0; i < _pawnIdBuffer.Count; i++)
      {
        int pawnId = _pawnIdBuffer[i];
        Pawn? hunter = FindSpawnedColonist(colonists, pawnId);
        if (hunter == null || !hunter.Drafted || hunter.Dead || hunter.Downed)
        {
          if (hunter == null || !hunter.Drafted || hunter.Dead)
          {
            tracker.RemoveId(pawnId);
          }
          continue;
        }

        TryAcquireAndAttackPrey(hunter, map);
      }
    }

    private static Pawn? FindSpawnedColonist(IReadOnlyList<Pawn> colonists, int thingId)
    {
      for (int i = 0; i < colonists.Count; i++)
      {
        if (colonists[i].thingIDNumber == thingId)
        {
          return colonists[i];
        }
      }
      return null;
    }

    private static void TryAcquireAndAttackPrey(Pawn hunter, Map map)
    {
      if (!IsHunterReady(hunter))
      {
        return;
      }

      Verb? verb = hunter.CurrentEffectiveVerb;
      if (verb == null || !verb.Available())
      {
        return;
      }

      float maxRange = verb.EffectiveRange;
      if (maxRange <= 0.1f)
      {
        return;
      }
      float maxRangeSq = maxRange * maxRange;

      var settings = AllowToolMod.SettingsData;
      bool designatedOnly = settings.DraftedHuntDesignatedOnly;
      bool finishDowned = settings.DraftedHuntFinishDowned;

      IReadOnlyList<Pawn> allPawns = map.mapPawns.AllPawnsSpawned;
      Pawn? bestTarget = null;
      float bestDistSq = float.MaxValue;

      for (int i = 0; i < allPawns.Count; i++)
      {
        Pawn candidate = allPawns[i];
        if (!IsValidWildPrey(candidate, map, designatedOnly, finishDowned))
        {
          continue;
        }

        float distSq = hunter.Position.DistanceToSquared(candidate.Position);
        if (distSq > maxRangeSq || distSq >= bestDistSq)
        {
          continue;
        }

        if (!verb.CanHitTargetFrom(hunter.Position, candidate))
        {
          continue;
        }

        if (!GenSight.LineOfSight(hunter.Position, candidate.Position, map))
        {
          continue;
        }

        bestDistSq = distSq;
        bestTarget = candidate;
      }

      if (bestTarget != null)
      {
        if (!hunter.TryStartAttack(bestTarget))
        {
          Job attackJob = JobMaker.MakeJob(
            verb.IsMeleeAttack ? JobDefOf.AttackMelee : JobDefOf.AttackStatic,
            bestTarget);
          attackJob.verbToUse = verb;
          hunter.jobs.TryTakeOrderedJob(attackJob, JobTag.Misc);
        }
      }
    }

    private static bool IsHunterReady(Pawn hunter)
    {
      if (hunter.WorkTagIsDisabled(WorkTags.Violent))
      {
        return false;
      }
      if (hunter.pather.Moving || hunter.stances.FullBodyBusy)
      {
        return false;
      }
      if (hunter.CurJobDef != JobDefOf.Wait_Combat)
      {
        return false;
      }
      if (hunter.TargetCurrentlyAimingAt.IsValid)
      {
        return false;
      }
      return !PawnUtility.PlayerForcedJobNowOrSoon(hunter);
    }

    private static bool IsValidWildPrey(
      Pawn candidate,
      Map map,
      bool designatedOnly,
      bool finishDowned)
    {
      if (candidate == null || !candidate.Spawned || candidate.Dead)
      {
        return false;
      }
      if (!candidate.IsAnimal || candidate.IsMutant)
      {
        return false;
      }
      // Exclude colony, allied, and bonded animals.
      if (candidate.Faction != null && !candidate.Faction.HostileTo(Faction.OfPlayer))
      {
        return false;
      }
      if (candidate.relations?.GetFirstDirectRelationPawn(PawnRelationDefOf.Bond) != null)
      {
        return false;
      }
      if (candidate.Downed && !finishDowned)
      {
        return false;
      }
      if (candidate.Position.Fogged(map))
      {
        return false;
      }
      if (designatedOnly &&
          map.designationManager.DesignationOn(candidate, DesignationDefOf.Hunt) == null)
      {
        return false;
      }
      return true;
    }
  }
}
