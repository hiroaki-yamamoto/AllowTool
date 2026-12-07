using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator unforbidding items and buildings in a dragged area, with
  /// clean-room icon toggle support.
  /// </summary>
  public sealed class Designator_Allow : Designator_AllowToolBase
  {
    private int _designatedCount;

    /// <inheritdoc />
    protected override string ToolId => "Allow";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture => AllowToolTextures.AllowHighlight;

    /// <summary>
    /// Initializes a new <see cref="Designator_Allow"/>.
    /// </summary>
    public Designator_Allow()
    {
      defaultLabel = "AllowTool_Allow_Label".Translate();
      defaultDesc = "AllowTool_Allow_Desc".Translate();
      hotKey = AllowToolDefOf.AllowTool_DesignatorAllow;
      soundSucceeded = SoundDefOf.Tick_High;
      SyncIcon();
    }

    /// <inheritdoc />
    public override GizmoResult GizmoOnGUI(
      Vector2 topLeft,
      float maxWidth,
      GizmoRenderParms parms)
    {
      SyncIcon();
      return base.GizmoOnGUI(topLeft, maxWidth, parms);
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
      if (t == null || !t.Spawned || t.Position.Fogged(Map))
      {
        return false;
      }
      CompForbiddable? comp = t.TryGetComp<CompForbiddable>();
      return comp != null && comp.Forbidden;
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
      ForbidUtility.SetForbidden(t, false, warnOnFail: false);
      _designatedCount++;
    }

    /// <inheritdoc />
    public override void DesignateMultiCell(IEnumerable<IntVec3> cells)
    {
      _designatedCount = 0;
      base.DesignateMultiCell(cells);
      string key = _designatedCount > 0
        ? "AllowTool_Allow_AreaSuccess"
        : "AllowTool_Allow_AreaFailure";
      Messages.Message(
        key.Translate(_designatedCount),
        _designatedCount > 0 ? MessageTypeDefOf.SilentInput : MessageTypeDefOf.RejectInput,
        historical: false);
    }

    private void SyncIcon()
    {
      icon = AllowToolMod.SettingsData.ReplaceForbidAllowIcons
        ? AllowToolTextures.Allow
        : TexCommand.ForbidOff;
    }
  }
}
