using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Shared base class for <see cref="Designator_Allow"/> and
  /// <see cref="Designator_Forbid"/> encapsulating forbiddable thing traversal,
  /// area feedback messaging, and clean-room icon toggle synchronization.
  /// </summary>
  public abstract class Designator_ForbiddableBase : Designator_AllowToolBase
  {
    private int _designatedCount;

    /// <summary>
    /// Gets the target forbidden state applied by this designator
    /// (<c>false</c> for Allow, <c>true</c> for Forbid).
    /// </summary>
    protected abstract bool TargetForbiddenState { get; }

    /// <summary>Gets the clean-room custom icon texture.</summary>
    protected abstract Texture2D CustomIcon { get; }

    /// <summary>Gets the vanilla fallback icon texture.</summary>
    protected abstract Texture2D VanillaIcon { get; }

    /// <summary>Gets the localization key for non-empty drag completion messages.</summary>
    protected abstract string AreaSuccessKey { get; }

    /// <summary>Gets the localization key for empty drag completion messages.</summary>
    protected abstract string AreaFailureKey { get; }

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
      return comp != null && comp.Forbidden != TargetForbiddenState;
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
      ForbidUtility.SetForbidden(t, TargetForbiddenState, warnOnFail: false);
      _designatedCount++;
    }

    /// <inheritdoc />
    public override void DesignateMultiCell(IEnumerable<IntVec3> cells)
    {
      _designatedCount = 0;
      base.DesignateMultiCell(cells);
      string key = _designatedCount > 0 ? AreaSuccessKey : AreaFailureKey;
      Messages.Message(
        key.Translate(_designatedCount),
        _designatedCount > 0 ? MessageTypeDefOf.SilentInput : MessageTypeDefOf.RejectInput,
        historical: false);
    }

    /// <summary>
    /// Updates <see cref="Command.icon"/> according to
    /// <see cref="Logic.AllowToolSettingsData.ReplaceForbidAllowIcons"/>.
    /// </summary>
    protected void SyncIcon()
    {
      icon = AllowToolMod.SettingsData.ReplaceForbidAllowIcons ? CustomIcon : VanillaIcon;
    }
  }
}
