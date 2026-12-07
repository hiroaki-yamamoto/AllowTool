using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Shared base class for AllowTool Architect designators providing unified
  /// visibility gating, modifier key queries, and drag highlight rendering.
  /// </summary>
  public abstract class Designator_AllowToolBase : Designator
  {
    private Material? _highlightMat;

    /// <summary>Gets the settings tool identifier used for visibility gating.</summary>
    protected abstract string ToolId { get; }

    /// <summary>Gets an optional custom highlight texture for dragged cells.</summary>
    protected virtual Texture2D? HighlightTexture => null;

    /// <inheritdoc />
    public override DrawStyleCategoryDef DrawStyleCategory =>
      DrawStyleCategoryDefOf.Orders;

    /// <inheritdoc />
    public override bool Visible =>
      base.Visible && AllowToolMod.SettingsData.IsToolEnabled(ToolId);

    /// <summary>
    /// Initializes common designator properties.
    /// </summary>
    protected Designator_AllowToolBase()
    {
      useMouseIcon = true;
      soundDragSustain = SoundDefOf.Designate_DragStandard;
      soundDragChanged = SoundDefOf.Designate_DragStandard_Changed;
    }

    /// <summary>Returns <c>true</c> if either Shift key is currently held.</summary>
    protected static bool IsShiftHeld()
    {
      return Event.current?.shift == true ||
        Input.GetKey(KeyCode.LeftShift) ||
        Input.GetKey(KeyCode.RightShift);
    }

    /// <summary>Returns <c>true</c> if Control (or Command on macOS) is currently held.</summary>
    protected static bool IsControlHeld()
    {
      return Event.current?.control == true ||
        Event.current?.command == true ||
        Input.GetKey(KeyCode.LeftControl) ||
        Input.GetKey(KeyCode.RightControl) ||
        Input.GetKey(KeyCode.LeftCommand) ||
        Input.GetKey(KeyCode.RightCommand);
    }

    /// <summary>Returns <c>true</c> if either Alt key is currently held.</summary>
    protected static bool IsAltHeld()
    {
      return Event.current?.alt == true ||
        Input.GetKey(KeyCode.LeftAlt) ||
        Input.GetKey(KeyCode.RightAlt);
    }

    /// <inheritdoc />
    public override void RenderHighlight(List<IntVec3> dragCells)
    {
      if (dragCells == null || dragCells.Count == 0)
      {
        return;
      }

      Texture2D? tex = HighlightTexture;
      if (tex == null)
      {
        base.RenderHighlight(dragCells);
        return;
      }

      _highlightMat ??= MaterialPool.MatFrom(
        new MaterialRequest(tex, ShaderDatabase.MetaOverlay));
      GenDraw.DrawFieldEdges(dragCells);
      for (int i = 0; i < dragCells.Count; i++)
      {
        IntVec3 cell = dragCells[i];
        if (CanDesignateCell(cell).Accepted)
        {
          GenDraw.DrawTargetHighlightWithLayer(
            cell, AltitudeLayer.MetaOverlays, _highlightMat);
        }
      }
    }
  }
}
