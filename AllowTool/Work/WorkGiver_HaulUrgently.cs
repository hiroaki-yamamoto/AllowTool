using System;
using System.Collections.Generic;
using AllowTool.Core;
using AllowTool.Logic;
using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Work
{
  /// <summary>
  /// WorkGiver scanning only active <c>HaulUrgentlyDesignation</c> entries in $O(D)$
  /// time to dispatch high-priority hauling jobs.
  /// </summary>
  public sealed class WorkGiver_HaulUrgently : WorkGiver_Scanner
  {
    private static readonly Action<Job> ReturnToPoolAction = JobMaker.ReturnToPool;

    /// <inheritdoc />
    public override Danger MaxPathDanger(Pawn pawn) => Danger.Deadly;

    /// <inheritdoc />
    public override bool ShouldSkip(Pawn pawn, bool forced = false)
    {
      DesignationDef? def = AllowToolDefOf.HaulUrgentlyDesignation;
      return def == null || !pawn.Map.designationManager.AnySpawnedDesignationOfDef(def);
    }

    /// <inheritdoc />
    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
    {
      DesignationDef? def = AllowToolDefOf.HaulUrgentlyDesignation;
      if (def == null)
      {
        yield break;
      }

      foreach (Designation des in pawn.Map.designationManager.SpawnedDesignationsOfDef(def))
      {
        Thing? target = des.target.Thing;
        if (target != null && target.Spawned)
        {
          yield return target;
        }
      }
    }

    /// <inheritdoc />
    public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
      return UrgentHaulJobSelector.HasJob(
        (pawn, t, forced),
        static s => CanUrgentlyHaulTarget(s.pawn, s.t, s.forced),
        static s => PickUpAndHaulBridge.TryCreateUrgentHaulJob(s.pawn, s.t, s.forced),
        static s => HaulAIUtility.HaulToStorageJob(s.pawn, s.t, s.forced),
        ReturnToPoolAction);
    }

    /// <inheritdoc />
    public override Job? JobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
      return UrgentHaulJobSelector.CreateJob(
        (pawn, t, forced),
        static s => CanUrgentlyHaulTarget(s.pawn, s.t, s.forced),
        static s => PickUpAndHaulBridge.TryCreateUrgentHaulJob(s.pawn, s.t, s.forced),
        static s => HaulAIUtility.HaulToStorageJob(s.pawn, s.t, s.forced));
    }

    private static bool CanUrgentlyHaulTarget(Pawn pawn, Thing t, bool forced)
    {
      if (pawn == null || t == null || !t.Spawned || pawn.Map == null)
      {
        return false;
      }

      DesignationDef? def = AllowToolDefOf.HaulUrgentlyDesignation;
      if (def == null || pawn.Map.designationManager.DesignationOn(t, def) == null)
      {
        return false;
      }

      return HaulAIUtility.PawnCanAutomaticallyHaulFast(pawn, t, forced);
    }
  }
}
