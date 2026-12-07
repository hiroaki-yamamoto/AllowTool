using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator marking haulable items with <c>HaulUrgentlyDesignation</c>,
  /// unforbidding them and optionally interrupting colonists when Shift is held.
  /// </summary>
  public sealed class Designator_HaulUrgently : Designator_AllowToolBase
  {
    private int _designatedCount;
    private bool _inMultiCellBatch;

    /// <inheritdoc />
    protected override string ToolId => "HaulUrgently";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture =>
      AllowToolTextures.HaulUrgentlyHighlight;

    /// <inheritdoc />
    protected override DesignationDef Designation =>
      AllowToolDefOf.HaulUrgentlyDesignation;

    /// <summary>
    /// Initializes a new <see cref="Designator_HaulUrgently"/>.
    /// </summary>
    public Designator_HaulUrgently()
    {
      defaultLabel = "AllowTool_HaulUrgently_Label".Translate();
      defaultDesc = "AllowTool_HaulUrgently_Desc".Translate();
      icon = AllowToolTextures.HaulUrgently;
      hotKey = AllowToolDefOf.AllowTool_DesignatorHaulUrgently;
      soundSucceeded = SoundDefOf.Designate_Haul;
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateCell(IntVec3 loc)
    {
      if (!loc.InBounds(Map) || loc.Fogged(Map))
      {
        return false;
      }

      List<Thing> things = loc.GetThingList(Map);
      for (int i = 0; i < things.Count; i++)
      {
        if (CanDesignateThing(things[i]).Accepted)
        {
          return true;
        }
      }
      return false;
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateThing(Thing t)
    {
      if (t == null || !t.Spawned || !t.def.EverHaulable || t.Position.Fogged(Map))
      {
        return false;
      }
      if (Map.designationManager.DesignationOn(t, Designation) != null)
      {
        return false;
      }
      return !StoreUtility.IsInValidBestStorage(t);
    }

    /// <inheritdoc />
    public override void DesignateSingleCell(IntVec3 c)
    {
      List<Thing> things = c.GetThingList(Map);
      for (int i = 0; i < things.Count; i++)
      {
        Thing t = things[i];
        if (CanDesignateThing(t).Accepted)
        {
          DesignateThing(t);
        }
      }
    }

    /// <inheritdoc />
    public override void DesignateThing(Thing t)
    {
      if (!CanDesignateThing(t).Accepted)
      {
        return;
      }

      Map.designationManager.AddDesignation(new Designation(t, Designation));
      ForbidUtility.SetForbidden(t, false, warnOnFail: false);
      _designatedCount++;
    }

    /// <inheritdoc />
    public override void DesignateMultiCell(IEnumerable<IntVec3> cells)
    {
      _designatedCount = 0;
      _inMultiCellBatch = true;
      try
      {
        base.DesignateMultiCell(cells);
      }
      finally
      {
        _inMultiCellBatch = false;
      }

      if (_designatedCount > 0 && ModifierKeys.IsShiftHeld())
      {
        InterruptEligibleHaulers(Map);
      }
    }

    /// <inheritdoc />
    protected override void FinalizeDesignationSucceeded()
    {
      base.FinalizeDesignationSucceeded();
      if (!_inMultiCellBatch && ModifierKeys.IsShiftHeld())
      {
        InterruptEligibleHaulers(Map);
      }
    }

    /// <inheritdoc />
    public override string LabelCapReverseDesignating(Thing t) =>
      "AllowTool_Reverse_HaulUrgently_Label".Translate();

    /// <inheritdoc />
    public override string DescReverseDesignating(Thing t) =>
      "AllowTool_Reverse_HaulUrgently_Desc".Translate();

    /// <inheritdoc />
    public override Texture2D IconReverseDesignating(
      Thing t,
      out float angle,
      out Vector2 offset)
    {
      angle = 0f;
      offset = Vector2.zero;
      return AllowToolTextures.HaulUrgently;
    }

    /// <summary>
    /// Interrupts idle or lower-priority colonists assigned to <c>HaulingUrgent</c>
    /// so they immediately pick up urgent hauling tasks.
    /// </summary>
    public static void InterruptEligibleHaulers(Map? map)
    {
      if (map == null || AllowToolDefOf.HaulingUrgent == null)
      {
        return;
      }

      IReadOnlyList<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;
      for (int i = 0; i < colonists.Count; i++)
      {
        Pawn pawn = colonists[i];
        if (pawn.Drafted || pawn.Dead || pawn.Downed || pawn.InMentalState)
        {
          continue;
        }
        if (pawn.workSettings == null ||
            !pawn.workSettings.WorkIsActive(AllowToolDefOf.HaulingUrgent))
        {
          continue;
        }
        if (PawnUtility.PlayerForcedJobNowOrSoon(pawn))
        {
          continue;
        }

        Job? curJob = pawn.CurJob;
        if (curJob != null && curJob.def == JobDefOf.HaulToCell)
        {
          continue;
        }

        pawn.jobs.EndCurrentJob(JobCondition.InterruptForced, startNewJob: true);
      }
    }
  }
}
