using AllowTool.Core;
using AllowTool.Logic;
using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Combat
{
  /// <summary>
  /// Evaluates idle drafted hunters and assigns attacks on valid wild prey within
  /// equipped weapon range and line of sight. Uses thread-local reusable buffers
  /// to guarantee thread safety and minimize per-tick allocations.
  /// </summary>
  public static class DraftedHuntEvaluator
  {
    [ThreadStatic]
    private static HashSet<int>? t_validDraftedIds;

    [ThreadStatic]
    private static List<Pawn>? t_readyHunters;

    [ThreadStatic]
    private static List<Pawn>? t_candidatePrey;

    /// <summary>
    /// Scans all Drafted Hunt enabled pawns on <paramref name="map"/> and assigns
    /// targets to idle pawns. Collects candidate prey at most once per evaluation
    /// tick and prunes stale tracker entries in $O(C + H)$ time.
    /// </summary>
    /// <param name="map">Active map.</param>
    /// <param name="tracker">Per-map tracker.</param>
    public static void EvaluateMap(Map map, DraftedHuntTracker tracker)
    {
      if (!AllowToolMod.SettingsData.EnableDraftedHunt || tracker.Count == 0)
      {
        return;
      }

      HashSet<int> validDraftedIds = t_validDraftedIds ??= new HashSet<int>();
      List<Pawn> readyHunters = t_readyHunters ??= new List<Pawn>(16);
      List<Pawn> candidatePrey = t_candidatePrey ??= new List<Pawn>(32);

      validDraftedIds.Clear();
      readyHunters.Clear();
      candidatePrey.Clear();

      try
      {
        IReadOnlyList<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;
        for (int i = 0; i < colonists.Count; i++)
        {
          Pawn colonist = colonists[i];
          if (!colonist.Drafted || colonist.Dead)
          {
            continue;
          }

          int id = colonist.thingIDNumber;
          if (!tracker.IsEnabled(colonist))
          {
            continue;
          }

          validDraftedIds.Add(id);
          if (!colonist.Downed && IsHunterReady(colonist))
          {
            readyHunters.Add(colonist);
          }
        }

        if (validDraftedIds.Count != tracker.Count)
        {
          tracker.RetainOnly(validDraftedIds);
        }

        if (readyHunters.Count == 0)
        {
          return;
        }

        CollectCandidatePrey(map, AllowToolMod.SettingsData, candidatePrey);
        if (candidatePrey.Count == 0)
        {
          return;
        }

        for (int i = 0; i < readyHunters.Count; i++)
        {
          TryAcquireAndAttackPrey(readyHunters[i], map, candidatePrey);
        }
      }
      finally
      {
        validDraftedIds.Clear();
        readyHunters.Clear();
        candidatePrey.Clear();
      }
    }

    private static void CollectCandidatePrey(
      Map map,
      AllowToolSettingsData settings,
      List<Pawn> destination)
    {
      bool designatedOnly = settings.DraftedHuntDesignatedOnly;
      bool finishDowned = settings.DraftedHuntFinishDowned;

      if (designatedOnly)
      {
        if (!map.designationManager.AnySpawnedDesignationOfDef(DesignationDefOf.Hunt))
        {
          return;
        }

        foreach (Designation des in map.designationManager.SpawnedDesignationsOfDef(
          DesignationDefOf.Hunt))
        {
          if (des.target.Thing is Pawn candidate &&
              IsValidWildPrey(candidate, map, finishDowned))
          {
            destination.Add(candidate);
          }
        }
        return;
      }

      IReadOnlyList<Pawn> allPawns = map.mapPawns.AllPawnsSpawned;
      for (int i = 0; i < allPawns.Count; i++)
      {
        Pawn candidate = allPawns[i];
        if (IsValidWildPrey(candidate, map, finishDowned))
        {
          destination.Add(candidate);
        }
      }
    }

    private static void TryAcquireAndAttackPrey(
      Pawn hunter,
      Map map,
      List<Pawn> candidatePrey)
    {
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

      Pawn? bestTarget = null;
      float bestDistSq = float.MaxValue;

      for (int i = 0; i < candidatePrey.Count; i++)
      {
        Pawn candidate = candidatePrey[i];
        if (candidate.Dead || !candidate.Spawned)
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
      return !candidate.Position.Fogged(map);
    }
  }
}
