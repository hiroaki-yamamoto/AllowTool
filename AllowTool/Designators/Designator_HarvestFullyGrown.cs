using AllowTool.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Designators
{
  /// <summary>
  /// Designator marking only mature, fully grown plants for harvest while
  /// protecting sacred/ritual trees and supporting Shift (crops) / Ctrl (trees) filters.
  /// </summary>
  public sealed class Designator_HarvestFullyGrown : Designator_AllowToolBase
  {
    /// <inheritdoc />
    protected override string ToolId => "HarvestFullyGrown";

    /// <inheritdoc />
    protected override Texture2D HighlightTexture =>
      AllowToolTextures.HarvestFullyGrownHighlight;

    /// <inheritdoc />
    protected override DesignationDef Designation => DesignationDefOf.HarvestPlant;

    /// <summary>
    /// Initializes a new <see cref="Designator_HarvestFullyGrown"/>.
    /// </summary>
    public Designator_HarvestFullyGrown()
    {
      defaultLabel = "AllowTool_HarvestFullyGrown_Label".Translate();
      defaultDesc = "AllowTool_HarvestFullyGrown_Desc".Translate();
      icon = AllowToolTextures.HarvestFullyGrown;
      hotKey = AllowToolDefOf.AllowTool_DesignatorHarvestFullyGrown;
      soundSucceeded = SoundDefOf.Designate_HarvestPlants;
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
      if (t is not Plant plant)
      {
        return false;
      }
      bool shift = ModifierKeys.IsShiftHeld();
      bool ctrl = ModifierKeys.IsControlHeld();
      return IsEligiblePlant(
        plant, Map, nonTreesOnly: shift && !ctrl,
        treesOnly: ctrl && !shift);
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
      if (t is not Plant plant || !CanDesignateThing(plant).Accepted)
      {
        return;
      }

      Map.designationManager.TryRemoveDesignationOn(plant, DesignationDefOf.CutPlant);
      Map.designationManager.AddDesignation(new Designation(plant, Designation));
    }

    /// <inheritdoc />
    public override string LabelCapReverseDesignating(Thing t) =>
      "AllowTool_Reverse_HarvestFullyGrown_Label".Translate();

    /// <inheritdoc />
    public override string DescReverseDesignating(Thing t) =>
      "AllowTool_Reverse_HarvestFullyGrown_Desc".Translate();

    /// <inheritdoc />
    public override Texture2D IconReverseDesignating(
      Thing t,
      out float angle,
      out Vector2 offset)
    {
      angle = 0f;
      offset = Vector2.zero;
      return AllowToolTextures.HarvestFullyGrown;
    }

    /// <summary>
    /// Checks whether <paramref name="plant"/> is fully mature, harvestable,
    /// not a protected sacred tree, and matches optional tree/crop filters.
    /// </summary>
    public static bool IsEligiblePlant(
      Plant? plant,
      Map? map,
      bool nonTreesOnly = false,
      bool treesOnly = false)
    {
      if (plant == null || map == null || !plant.Spawned || plant.Position.Fogged(map))
      {
        return false;
      }
      if (SacredPlantFilter.IsProtectedSacredPlant(plant))
      {
        return false;
      }
      if (!plant.HarvestableNow ||
          plant.LifeStage != PlantLifeStage.Mature ||
          plant.Growth < 0.999f)
      {
        return false;
      }
      if (map.designationManager.DesignationOn(
        plant, DesignationDefOf.HarvestPlant) != null)
      {
        return false;
      }

      bool isTree = plant.def.plant?.IsTree == true;
      if (nonTreesOnly && isTree)
      {
        return false;
      }
      if (treesOnly && !isTree)
      {
        return false;
      }
      return true;
    }
  }
}
