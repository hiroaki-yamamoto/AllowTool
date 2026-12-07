using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Shared base class for AllowTool Architect designators providing unified
  /// visibility gating and drag highlight rendering.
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

    /// <summary>
    /// Creates a per-frame predicate used by <see cref="RenderHighlight"/> to test
    /// each dragged cell. Subclasses may override this to hoist frame-invariant setup
    /// out of the per-cell loop.
    /// </summary>
    protected virtual Func<IntVec3, bool> CreateHighlightCellPredicate()
    {
      return cell => CanDesignateCell(cell).Accepted;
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

      Func<IntVec3, bool> canHighlightCell = CreateHighlightCellPredicate();
      for (int i = 0; i < dragCells.Count; i++)
      {
        IntVec3 cell = dragCells[i];
        if (canHighlightCell(cell))
        {
          GenDraw.DrawTargetHighlightWithLayer(
            cell, AltitudeLayer.MetaOverlays, _highlightMat);
        }
      }
    }
  }
}
