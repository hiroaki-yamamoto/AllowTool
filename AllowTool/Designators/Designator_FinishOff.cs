using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator marking downed living pawns for execution via <c>FinishOffDesignation</c>.
  /// Excludes colonists, allies, and tame colony pawns unless Shift is held.
  /// </summary>
  public sealed class Designator_FinishOff : Designator_AllowToolBase
  {
    /// <inheritdoc />
    protected override string ToolId => "FinishOff";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture =>
      AllowToolTextures.FinishOffHighlight;

    /// <inheritdoc />
    protected override DesignationDef Designation =>
      AllowToolDefOf.FinishOffDesignation;

    /// <summary>
    /// Initializes a new <see cref="Designator_FinishOff"/>.
    /// </summary>
    public Designator_FinishOff()
    {
      defaultLabel = "AllowTool_FinishOff_Label".Translate();
      defaultDesc = "AllowTool_FinishOff_Desc".Translate();
      icon = AllowToolTextures.FinishOff;
      hotKey = AllowToolDefOf.AllowTool_DesignatorFinishOff;
      soundSucceeded = SoundDefOf.Designate_Slaughter;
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
      if (t is not Pawn pawn)
      {
        return false;
      }
      return IsEligibleTarget(pawn, Map, includeFriendly: IsShiftHeld());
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
      if (t is Pawn pawn && CanDesignateThing(pawn).Accepted)
      {
        Map.designationManager.AddDesignation(new Designation(pawn, Designation));
      }
    }

    /// <inheritdoc />
    public override string LabelCapReverseDesignating(Thing t) =>
      "AllowTool_Reverse_FinishOff_Label".Translate();

    /// <inheritdoc />
    public override string DescReverseDesignating(Thing t) =>
      "AllowTool_Reverse_FinishOff_Desc".Translate();

    /// <inheritdoc />
    public override Texture2D IconReverseDesignating(
      Thing t,
      out float angle,
      out Vector2 offset)
    {
      angle = 0f;
      offset = Vector2.zero;
      return AllowToolTextures.FinishOff;
    }

    /// <summary>
    /// Checks whether <paramref name="pawn"/> is a valid Finish Off target on <paramref name="map"/>.
    /// </summary>
    public static bool IsEligibleTarget(
      Pawn? pawn,
      Map? map,
      bool includeFriendly)
    {
      if (pawn == null || map == null || !pawn.Spawned ||
          pawn.Dead || !pawn.Downed || pawn.Position.Fogged(map))
      {
        return false;
      }

      if (map.designationManager.DesignationOn(
        pawn, AllowToolDefOf.FinishOffDesignation) != null)
      {
        return false;
      }

      if (!includeFriendly && IsFriendlyOrColonyPawn(pawn))
      {
        return false;
      }

      return true;
    }

    /// <summary>
    /// Returns <c>true</c> when <paramref name="pawn"/> belongs to the player,
    /// is held by the player, or belongs to a non-hostile faction.
    /// </summary>
    public static bool IsFriendlyOrColonyPawn(Pawn pawn)
    {
      if (pawn.IsColonist || pawn.IsPrisonerOfColony || pawn.IsSlaveOfColony)
      {
        return true;
      }
      if (pawn.HostFaction == Faction.OfPlayer)
      {
        return true;
      }
      return pawn.Faction != null && !pawn.Faction.HostileTo(Faction.OfPlayer);
    }
  }
}
