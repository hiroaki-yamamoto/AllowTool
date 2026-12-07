using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Work
{
  /// <summary>
  /// WorkGiver scanning <c>FinishOffDesignation</c> targets in $O(D)$ time while
  /// enforcing violence capability and minimum Melee skill requirements.
  /// </summary>
  public sealed class WorkGiver_FinishOff : WorkGiver_Scanner
  {
    /// <inheritdoc />
    public override PathEndMode PathEndMode => PathEndMode.Touch;

    /// <inheritdoc />
    public override Danger MaxPathDanger(Pawn pawn) => Danger.Deadly;

    /// <inheritdoc />
    public override bool ShouldSkip(Pawn pawn, bool forced = false)
    {
      DesignationDef? def = AllowToolDefOf.FinishOffDesignation;
      if (def == null || !pawn.Map.designationManager.AnySpawnedDesignationOfDef(def))
      {
        return true;
      }
      if (pawn.WorkTagIsDisabled(WorkTags.Violent))
      {
        return true;
      }
      return !HasRequiredMeleeSkill(pawn);
    }

    /// <inheritdoc />
    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
    {
      DesignationDef? def = AllowToolDefOf.FinishOffDesignation;
      if (def == null)
      {
        yield break;
      }

      foreach (Designation des in pawn.Map.designationManager.SpawnedDesignationsOfDef(def))
      {
        if (des.target.Thing is Pawn target && target.Spawned)
        {
          yield return target;
        }
      }
    }

    /// <inheritdoc />
    public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
      if (t is not Pawn target || !target.Spawned || target.Dead || !target.Downed)
      {
        return false;
      }
      if (pawn.WorkTagIsDisabled(WorkTags.Violent) || !HasRequiredMeleeSkill(pawn))
      {
        return false;
      }
      if (pawn.Map.designationManager.DesignationOn(
        target, AllowToolDefOf.FinishOffDesignation) == null)
      {
        return false;
      }
      return pawn.CanReserveAndReach(
        target, PathEndMode.Touch, Danger.Deadly, ignoreOtherReservations: forced);
    }

    /// <inheritdoc />
    public override Job? JobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
      if (!HasJobOnThing(pawn, t, forced))
      {
        return null;
      }
      return JobMaker.MakeJob(AllowToolDefOf.FinishOffPawn, t);
    }

    /// <summary>
    /// Checks whether <paramref name="pawn"/> meets the configured minimum Melee skill.
    /// </summary>
    public static bool HasRequiredMeleeSkill(Pawn pawn)
    {
      int minSkill = AllowToolMod.SettingsData.FinishOffMinMeleeSkill;
      if (minSkill <= 0)
      {
        return true;
      }
      SkillRecord? melee = pawn.skills?.GetSkill(SkillDefOf.Melee);
      return melee != null && melee.Level >= minSkill;
    }
  }
}
