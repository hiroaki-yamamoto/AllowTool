using System.Collections.Generic;
using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace AllowTool.Designators
{
  /// <summary>
  /// Instant non-drag command unforbidding all un-fogged items across the map.
  /// Hold Control/Command to include buildings; hold Shift to include non-fresh corpses.
  /// </summary>
  public sealed class Designator_AllowAll : Designator_AllowToolBase
  {
    /// <inheritdoc />
    protected override string ToolId => "AllowAll";

    /// <summary>
    /// Initializes a new <see cref="Designator_AllowAll"/>.
    /// </summary>
    public Designator_AllowAll()
    {
      defaultLabel = "AllowTool_AllowAll_Label".Translate();
      defaultDesc = "AllowTool_AllowAll_Desc".Translate();
      icon = AllowToolTextures.AllowAll;
      hotKey = AllowToolDefOf.AllowTool_DesignatorAllowAll;
      soundSucceeded = SoundDefOf.Tick_High;
    }

    /// <inheritdoc />
    public override AcceptanceReport CanDesignateCell(IntVec3 loc) => false;

    /// <inheritdoc />
    public override void ProcessInput(Event ev)
    {
      if (!CheckCanInteract())
      {
        return;
      }
      ExecuteOnMap(Map, IsControlHeld(), IsShiftHeld());
    }

    /// <summary>
    /// Unforbids all qualifying un-fogged things on <paramref name="map"/>.
    /// </summary>
    /// <param name="map">Active map.</param>
    /// <param name="includeBuildings">Whether to include buildings.</param>
    /// <param name="includeSpoiledCorpses">Whether to include rotting/dessicated corpses.</param>
    public static void ExecuteOnMap(
      Map? map,
      bool includeBuildings,
      bool includeSpoiledCorpses)
    {
      if (map == null)
      {
        return;
      }

      List<Thing> allThings = map.listerThings.AllThings;
      int count = 0;

      for (int i = 0; i < allThings.Count; i++)
      {
        Thing thing = allThings[i];
        if (!thing.Spawned || thing.Position.Fogged(map))
        {
          continue;
        }
        if (!includeBuildings && thing is Building)
        {
          continue;
        }
        if (!includeSpoiledCorpses &&
            thing is Corpse corpse &&
            corpse.GetRotStage() != RotStage.Fresh)
        {
          continue;
        }

        CompForbiddable? comp = thing.TryGetComp<CompForbiddable>();
        if (comp != null && comp.Forbidden)
        {
          ForbidUtility.SetForbidden(thing, false, warnOnFail: false);
          count++;
        }
      }

      if (count > 0)
      {
        SoundDefOf.Tick_High.PlayOneShotOnCamera(map);
        Messages.Message(
          "AllowTool_AllowAll_Success".Translate(count),
          MessageTypeDefOf.SilentInput,
          historical: false);
      }
      else
      {
        SoundDefOf.Designate_Failed.PlayOneShotOnCamera(map);
        Messages.Message(
          "AllowTool_AllowAll_None".Translate(),
          MessageTypeDefOf.RejectInput,
          historical: false);
      }
    }
  }
}
