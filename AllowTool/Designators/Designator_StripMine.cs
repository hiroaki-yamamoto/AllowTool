using System.Collections.Generic;
using AllowTool.Core;
using AllowTool.Logic;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator applying a configurable cross-shaft mining grid over mineable tiles.
  /// </summary>
  public sealed class Designator_StripMine : Designator_AllowToolBase
  {
    private IntVec3 _dragAnchorCell;
    private bool _wasDragging;

    /// <inheritdoc />
    protected override string ToolId => "StripMine";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture =>
      AllowToolTextures.StripMineHighlight;

    /// <inheritdoc />
    protected override DesignationDef Designation => DesignationDefOf.Mine;

    /// <inheritdoc />
    public override DrawStyleCategoryDef DrawStyleCategory =>
      DrawStyleCategoryDefOf.Mine;

    /// <inheritdoc />
    public override bool DragDrawMeasurements => true;

    /// <summary>
    /// Initializes a new <see cref="Designator_StripMine"/>.
    /// </summary>
    public Designator_StripMine()
    {
      defaultLabel = "AllowTool_StripMine_Label".Translate();
      defaultDesc = "AllowTool_StripMine_Desc".Translate();
      icon = AllowToolTextures.StripMine;
      hotKey = AllowToolDefOf.AllowTool_DesignatorStripMine;
      soundDragSustain = SoundDefOf.Designate_DragStandard;
      soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
      soundSucceeded = SoundDefOf.Designate_Mine;
    }

    /// <inheritdoc />
    public override void Selected()
    {
      base.Selected();
      _wasDragging = false;
      _dragAnchorCell = UI.MouseCell();

      if (AllowToolMod.SettingsData.StripMineShowWindow || IsShiftHeld())
      {
        Window_StripMine.OpenOrFocus();
      }
    }

    /// <inheritdoc />
    public override void SelectedUpdate()
    {
      base.SelectedUpdate();
      bool isDragging = Find.DesignatorManager.Dragger.Dragging;
      if (!isDragging)
      {
        _dragAnchorCell = UI.MouseCell();
      }
      else if (!_wasDragging)
      {
        _dragAnchorCell = UI.MouseCell();
      }
      _wasDragging = isDragging;
    }

    /// <inheritdoc />
    public override void DoExtraGuiControls(float leftX, float bottomY)
    {
      base.DoExtraGuiControls(leftX, bottomY);
      var btnRect = new Rect(leftX, bottomY - 32f, 180f, 28f);
      if (Widgets.ButtonText(btnRect, "AllowTool_StripMine_ConfigButton".Translate()))
      {
        Window_StripMine.OpenOrFocus();
      }
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateCell(IntVec3 loc)
    {
      if (!loc.InBounds(Map) || loc.Fogged(Map))
      {
        return false;
      }

      AllowToolSettingsData settings = AllowToolMod.SettingsData;
      if (!StripMinePatternCalculator.ShouldMineCell(
        loc.x,
        loc.z,
        _dragAnchorCell.x,
        _dragAnchorCell.z,
        settings.StripMineHorizontalSpacing,
        settings.StripMineVerticalSpacing,
        settings.StripMineVariableOffset))
      {
        return false;
      }

      Building mineable = loc.GetFirstMineable(Map);
      if (mineable == null)
      {
        return false;
      }

      return Map.designationManager.DesignationAt(loc, DesignationDefOf.Mine) == null;
    }

    /// <inheritdoc />
    public override void DesignateSingleCell(IntVec3 c)
    {
      if (CanDesignateCell(c).Accepted)
      {
        Map.designationManager.AddDesignation(
          new Designation(c, DesignationDefOf.Mine));
      }
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateThing(Thing t)
    {
      if (t == null || !t.def.mineable)
      {
        return false;
      }
      return CanDesignateCell(t.Position);
    }

    /// <inheritdoc />
    public override void DesignateThing(Thing t)
    {
      if (t != null)
      {
        DesignateSingleCell(t.Position);
      }
    }
  }
}
