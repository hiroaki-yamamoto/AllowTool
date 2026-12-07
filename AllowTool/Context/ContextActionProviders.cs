using AllowTool.Core;
using AllowTool.Designators;
using AllowTool.Logic;
using RimWorld;
using Verse;

namespace AllowTool.Context
{
  /// <summary>
  /// Registers all built-in AllowTool and vanilla Orders designator context actions
  /// at startup using compile-time types.
  /// </summary>
  public static class ContextActionProviders
  {
    private static int _registered;

    /// <summary>
    /// Registers all 14 context action provider groups once in a thread-safe manner.
    /// </summary>
    public static void RegisterAll()
    {
      if (Interlocked.Exchange(ref _registered, 1) != 0)
      {
        return;
      }

      RegisterCustomToolActions();
      RegisterVanillaToolActions();
    }

    private static void RegisterCustomToolActions()
    {
      ContextActionRegistry.Register<Designator_Allow>(
        new ContextAction(
          "AllowTool_Context_AllowVisible",
          SoundDefOf.Tick_High,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachVisibleThing),
          "AllowTool_Context_AllowVisible_Result"));

      ContextActionRegistry.Register<AllowTool.Designators.Designator_Forbid>(
        new ContextAction(
          "AllowTool_Context_ForbidVisible",
          SoundDefOf.Tick_Low,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachVisibleThing),
          "AllowTool_Context_ForbidVisible_Result"));

      ContextActionRegistry.Register<Designator_SelectSimilar>(
        new ContextAction(
          "AllowTool_Context_SelectSimilarMap",
          SoundDefOf.ThingSelected,
          (_, _) => Designator_SelectSimilar.HasSelectedTemplate(),
          (map, _) => SelectSimilarInScope(map, MapTargetQuery.ForEachMapThing)),
        new ContextAction(
          "AllowTool_Context_SelectSimilarVisible",
          SoundDefOf.ThingSelected,
          (_, _) => Designator_SelectSimilar.HasSelectedTemplate(),
          (map, _) => SelectSimilarInScope(map, MapTargetQuery.ForEachVisibleThing)),
        new ContextAction(
          "AllowTool_Context_SelectSimilarHome",
          SoundDefOf.ThingSelected,
          (map, _) => Designator_SelectSimilar.HasSelectedTemplate() &&
                      map.areaManager?.Home != null,
          (map, _) => SelectSimilarInScope(map, MapTargetQuery.ForEachHomeAreaThing)));

      ContextActionRegistry.Register<Designator_HaulUrgently>(
        new ContextAction(
          "AllowTool_Context_HaulUrgentlyVisible",
          SoundDefOf.Designate_Haul,
          (map, _) => map != null,
          (map, des) =>
          {
            int count = MapTargetQuery.DesignateInScope(
              map, des, MapTargetQuery.ForEachVisibleThing);
            if (count > 0 && ModifierKeys.IsShiftHeld())
            {
              Designator_HaulUrgently.InterruptEligibleHaulers(map);
            }
            return count;
          },
          "AllowTool_Context_HaulUrgently_Result"),
        new ContextAction(
          "AllowTool_Context_HaulUrgentlyMap",
          SoundDefOf.Designate_Haul,
          (map, _) => map != null,
          (map, des) =>
          {
            int count = MapTargetQuery.DesignateInScope(
              map, des, ForEachMapHaulable);
            if (count > 0 && ModifierKeys.IsShiftHeld())
            {
              Designator_HaulUrgently.InterruptEligibleHaulers(map);
            }
            return count;
          },
          "AllowTool_Context_HaulUrgently_Result"));

      ContextActionRegistry.Register<Designator_FinishOff>(
        new ContextAction(
          "AllowTool_Context_FinishOffAll",
          SoundDefOf.Designate_Slaughter,
          (map, _) => map != null,
          (map, des) =>
          {
            bool includeFriendly = ModifierKeys.IsShiftHeld();
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            int count = 0;
            for (int i = 0; i < pawns.Count; i++)
            {
              Pawn p = pawns[i];
              if (Designator_FinishOff.IsEligibleTarget(p, map, includeFriendly))
              {
                map.designationManager.AddDesignation(
                  new Designation(p, AllowToolDefOf.FinishOffDesignation));
                count++;
              }
            }
            return count;
          },
          "AllowTool_Context_FinishOff_Result"));

      ContextActionRegistry.Register<Designator_HarvestFullyGrown>(
        new ContextAction(
          "AllowTool_Context_HarvestFullyGrownMap",
          SoundDefOf.Designate_HarvestPlants,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, ForEachMapPlant,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_Harvest_Result"),
        new ContextAction(
          "AllowTool_Context_HarvestFullyGrownHome",
          SoundDefOf.Designate_HarvestPlants,
          (map, _) => map.areaManager?.Home != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachHomeAreaThing,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_Harvest_Result"));
    }

    private static void RegisterVanillaToolActions()
    {
      ContextActionRegistry.Register<Designator_Mine>(
        new ContextAction(
          "AllowTool_Context_MineConnected",
          SoundDefOf.Designate_Mine,
          (map, _) => HasConnectedMineSeeds(map),
          (map, _) => ExecuteMineConnected(map),
          "AllowTool_Context_MineConnected_Result"),
        new ContextAction(
          "AllowTool_Context_SelectStripMine",
          SoundDefOf.Click,
          (_, _) => AllowToolMod.SettingsData.IsToolEnabled("StripMine"),
          (_, _) =>
          {
            Designator_StripMine? strip =
              ToolRegistry.FindOrdersDesignator<Designator_StripMine>();
            if (strip != null)
            {
              Find.DesignatorManager.Select(strip);
              return 1;
            }
            return 0;
          }));

      ContextActionRegistry.Register<Designator_Haul>(
        new ContextAction(
          "AllowTool_Context_HaulAll",
          SoundDefOf.Designate_Haul,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, ForEachMapHaulable),
          "AllowTool_Context_HaulAll_Result"));

      ContextActionRegistry.Register<Designator_Strip>(
        new ContextAction(
          "AllowTool_Context_StripAllEnemies",
          SoundDefOf.Designate_Claim,
          (map, _) => map != null,
          (map, des) => ExecuteStripAllEnemies(map, des),
          "AllowTool_Context_StripEnemies_Result"));

      ContextActionRegistry.Register<Designator_PlantsHarvest>(
        new ContextAction(
          "AllowTool_Context_HarvestAll",
          SoundDefOf.Designate_HarvestPlants,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, ForEachMapPlant,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_Harvest_Result"),
        new ContextAction(
          "AllowTool_Context_HarvestHome",
          SoundDefOf.Designate_HarvestPlants,
          (map, _) => map.areaManager?.Home != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachHomeAreaThing,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_Harvest_Result"));

      ContextActionRegistry.Register<Designator_PlantsHarvestWood>(
        new ContextAction(
          "AllowTool_Context_ChopAllWood",
          SoundDefOf.Designate_HarvestWood,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, ForEachMapPlant,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_ChopWood_Result"),
        new ContextAction(
          "AllowTool_Context_ChopWoodHome",
          SoundDefOf.Designate_HarvestWood,
          (map, _) => map.areaManager?.Home != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachHomeAreaThing,
            t => !SacredPlantFilter.IsProtectedSacredPlant(t)),
          "AllowTool_Context_ChopWood_Result"));

      ContextActionRegistry.Register<Designator_PlantsCut>(
        new ContextAction(
          "AllowTool_Context_CutBlighted",
          SoundDefOf.Designate_CutPlants,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, ForEachMapPlant,
            t => t is Plant p && p.Blighted && !SacredPlantFilter.IsProtectedSacredPlant(p)),
          "AllowTool_Context_CutBlighted_Result"));

      ContextActionRegistry.Register<Designator_Hunt>(
        new ContextAction(
          "AllowTool_Context_HuntAll",
          SoundDefOf.Designate_Hunt,
          (map, _) => map != null,
          (map, des) => MapTargetQuery.DesignateInScope(
            map, des, MapTargetQuery.ForEachSpawnedPawn),
          "AllowTool_Context_HuntAll_Result"));

      ContextActionRegistry.Register<Designator_Cancel>(
        new ContextAction(
          "AllowTool_Context_CancelOfType",
          SoundDefOf.Designate_Cancel,
          (map, _) => HasCancelableSelection(map),
          (map, _) => ExecuteCancelOfType(map),
          "AllowTool_Context_Cancel_Result"),
        new ContextAction(
          "AllowTool_Context_CancelBlueprints",
          SoundDefOf.Designate_Cancel,
          (map, _) => map != null,
          (map, des) =>
            MapTargetQuery.DesignateInScope(map, des, ForEachMapBlueprint) +
            MapTargetQuery.DesignateInScope(map, des, ForEachMapBuildingFrame),
          "AllowTool_Context_Cancel_Result"),
        new ContextAction(
          "AllowTool_Context_CancelAllOrders",
          SoundDefOf.Designate_Cancel,
          (map, _) => map != null,
          (map, des) => ExecuteCancelAllOrders(map, des),
          "AllowTool_Context_Cancel_Result"));
    }

    private static void ForEachMapPlant(Map map, Action<Thing> visitor) =>
      MapTargetQuery.ForEachMapThingInGroup(map, ThingRequestGroup.Plant, visitor);

    private static void ForEachMapHaulable(Map map, Action<Thing> visitor) =>
      MapTargetQuery.ForEachMapThingInGroup(map, ThingRequestGroup.HaulableEver, visitor);

    private static void ForEachMapBlueprint(Map map, Action<Thing> visitor) =>
      MapTargetQuery.ForEachMapThingInGroup(map, ThingRequestGroup.Blueprint, visitor);

    private static void ForEachMapBuildingFrame(Map map, Action<Thing> visitor) =>
      MapTargetQuery.ForEachMapThingInGroup(map, ThingRequestGroup.BuildingFrame, visitor);

    private static int SelectSimilarInScope(
      Map map,
      Action<Map, Action<Thing>> scopeEnumerator)
    {
      List<SelectionMatcher.ItemTemplateKey> templates =
        Designator_SelectSimilar.CollectSelectedTemplates();
      if (templates.Count == 0)
      {
        return 0;
      }

      var candidates = new List<Thing>();
      scopeEnumerator(map, t =>
      {
        if (t.def.selectable)
        {
          candidates.Add(t);
        }
      });

      bool append = ModifierKeys.IsShiftHeld();
      bool bypassLimit = ModifierKeys.IsAltHeld();
      IntVec3 anchor = Find.CameraDriver.MapPosition;

      Designator_SelectSimilar.ApplySelection(
        templates, candidates, anchor, append, bypassLimit, map);
      return Find.Selector.NumSelected;
    }

    /// <summary>
    /// Checks whether there is at least one mineable ore seed (designated or selected).
    /// </summary>
    public static bool HasConnectedMineSeeds(Map map)
    {
      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is Building b && b.Spawned && b.def.mineable)
        {
          return true;
        }
      }

      foreach (Designation des in map.designationManager.SpawnedDesignationsOfDef(
        DesignationDefOf.Mine))
      {
        Building mineable = des.target.Cell.GetFirstMineable(map);
        if (mineable != null && mineable.def.building.isResourceRock)
        {
          return true;
        }
      }
      return false;
    }

    /// <summary>
    /// Executes iterative BFS from designated or selected mineable ore tiles
    /// up to <see cref="AllowToolSettingsData.MaxConnectedMineCellsLimit"/>.
    /// </summary>
    public static int ExecuteMineConnected(Map map)
    {
      var seedsByDef = new Dictionary<ThingDef, List<GridCoord>>();

      // 1. Existing Mine designations on resource rock (ores)
      foreach (Designation des in map.designationManager.SpawnedDesignationsOfDef(
        DesignationDefOf.Mine))
      {
        IntVec3 cell = des.target.Cell;
        if (!cell.InBounds(map) || cell.Fogged(map))
        {
          continue;
        }
        Building mineable = cell.GetFirstMineable(map);
        if (mineable != null && mineable.def.building.isResourceRock)
        {
          AddSeed(seedsByDef, mineable.def, cell);
        }
      }

      // 2. Currently selected mineable tiles
      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is Building b && b.Spawned && b.def.mineable &&
            !b.Position.Fogged(map))
        {
          AddSeed(seedsByDef, b.def, b.Position);
        }
      }

      if (seedsByDef.Count == 0)
      {
        return 0;
      }

      int maxCells = AllowToolMod.SettingsData.MaxConnectedMineCellsLimit;
      int newlyDesignated = 0;

      foreach (KeyValuePair<ThingDef, List<GridCoord>> kvp in seedsByDef)
      {
        if (newlyDesignated >= maxCells)
        {
          break;
        }

        ThingDef targetDef = kvp.Key;
        int remainingBudget = maxCells - newlyDesignated;
        List<GridCoord> cluster = ConnectedClusterFinder.FindCluster(
          kvp.Value,
          coord =>
          {
            var c = new IntVec3(coord.X, 0, coord.Z);
            if (!c.InBounds(map) || c.Fogged(map))
            {
              return false;
            }
            Building m = c.GetFirstMineable(map);
            return m != null && m.def == targetDef;
          },
          remainingBudget,
          includeDiagonals: true);

        for (int i = 0; i < cluster.Count; i++)
        {
          var cell = new IntVec3(cluster[i].X, 0, cluster[i].Z);
          if (map.designationManager.DesignationAt(cell, DesignationDefOf.Mine) == null)
          {
            map.designationManager.AddDesignation(
              new Designation(cell, DesignationDefOf.Mine));
            newlyDesignated++;
          }
        }
      }

      return newlyDesignated;
    }

    private static void AddSeed(
      Dictionary<ThingDef, List<GridCoord>> seedsByDef,
      ThingDef def,
      IntVec3 cell)
    {
      if (!seedsByDef.TryGetValue(def, out List<GridCoord>? list))
      {
        list = new List<GridCoord>();
        seedsByDef[def] = list;
      }
      list.Add(new GridCoord(cell.x, cell.z));
    }

    private static int ExecuteStripAllEnemies(Map map, Designator des)
    {
      int count = 0;
      MapTargetQuery.ForEachSpawnedPawn(map, thing =>
      {
        if (thing is Pawn p && p.Downed && p.Faction != null &&
            p.Faction.HostileTo(Faction.OfPlayer) &&
            des.CanDesignateThing(p).Accepted)
        {
          des.DesignateThing(p);
          count++;
        }
      });

      MapTargetQuery.ForEachMapThingInGroup(map, ThingRequestGroup.Corpse, thing =>
      {
        if (thing is Corpse c && c.InnerPawn?.Faction != null &&
            c.InnerPawn.Faction.HostileTo(Faction.OfPlayer) &&
            des.CanDesignateThing(c).Accepted)
        {
          des.DesignateThing(c);
          count++;
        }
      });
      return count;
    }

    /// <summary>
    /// Checks whether any currently selected thing carries a cancelable designation
    /// or is a blueprint/frame.
    /// </summary>
    public static bool HasCancelableSelection(Map map)
    {
      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is Thing t && t.Spawned)
        {
          if (t is Blueprint || t is Frame)
          {
            return true;
          }
          List<Designation> thingDes = map.designationManager.AllDesignationsOn(t);
          for (int d = 0; d < thingDes.Count; d++)
          {
            if (thingDes[d].def.designateCancelable)
            {
              return true;
            }
          }
          List<Designation> cellDes = map.designationManager.AllDesignationsAt(t.Position);
          for (int d = 0; d < cellDes.Count; d++)
          {
            if (cellDes[d].def.designateCancelable)
            {
              return true;
            }
          }
        }
      }
      return false;
    }

    /// <summary>
    /// Cancels all map designations matching those on currently selected items,
    /// or matching blueprints/frames if selected.
    /// </summary>
    public static int ExecuteCancelOfType(Map map)
    {
      var desDefs = new HashSet<DesignationDef>();
      bool cancelBlueprints = false;
      bool cancelFrames = false;

      List<object> selected = Find.Selector.SelectedObjectsListForReading;
      for (int i = 0; i < selected.Count; i++)
      {
        if (selected[i] is not Thing t || !t.Spawned)
        {
          continue;
        }
        if (t is Blueprint)
        {
          cancelBlueprints = true;
        }
        else if (t is Frame)
        {
          cancelFrames = true;
        }

        List<Designation> onThing = map.designationManager.AllDesignationsOn(t);
        for (int d = 0; d < onThing.Count; d++)
        {
          if (onThing[d].def.designateCancelable)
          {
            desDefs.Add(onThing[d].def);
          }
        }

        List<Designation> atCell = map.designationManager.AllDesignationsAt(t.Position);
        for (int d = 0; d < atCell.Count; d++)
        {
          if (atCell[d].def.designateCancelable)
          {
            desDefs.Add(atCell[d].def);
          }
        }
      }

      int cancelled = 0;
      if (desDefs.Count > 0)
      {
        var toRemove = new List<Designation>();
        List<Designation> all = map.designationManager.AllDesignations;
        for (int i = 0; i < all.Count; i++)
        {
          if (desDefs.Contains(all[i].def))
          {
            toRemove.Add(all[i]);
          }
        }
        for (int i = 0; i < toRemove.Count; i++)
        {
          map.designationManager.RemoveDesignation(toRemove[i]);
          cancelled++;
        }
      }

      if (cancelBlueprints)
      {
        ForEachMapBlueprint(map, thing =>
        {
          thing.Destroy(DestroyMode.Cancel);
          cancelled++;
        });
      }

      if (cancelFrames)
      {
        ForEachMapBuildingFrame(map, thing =>
        {
          thing.Destroy(DestroyMode.Cancel);
          cancelled++;
        });
      }

      return cancelled;
    }

    private static int ExecuteCancelAllOrders(Map map, Designator cancelDes)
    {
      int cancelled = 0;

      var toRemove = new List<Designation>();
      List<Designation> all = map.designationManager.AllDesignations;
      for (int i = 0; i < all.Count; i++)
      {
        if (all[i].def.designateCancelable)
        {
          toRemove.Add(all[i]);
        }
      }
      for (int i = 0; i < toRemove.Count; i++)
      {
        map.designationManager.RemoveDesignation(toRemove[i]);
        cancelled++;
      }

      cancelled += MapTargetQuery.DesignateInScope(map, cancelDes, ForEachMapBlueprint);
      cancelled += MapTargetQuery.DesignateInScope(map, cancelDes, ForEachMapBuildingFrame);

      return cancelled;
    }
  }
}
