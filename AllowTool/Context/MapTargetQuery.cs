using RimWorld;
using Verse;

namespace AllowTool.Context
{
  /// <summary>
  /// Shared spatial and group-indexed scope traversal helpers for context menu
  /// actions, deduplicating multi-cell things and taking mutation-safe snapshots.
  /// </summary>
  public static class MapTargetQuery
  {
    /// <summary>
    /// Returns the currently visible camera <see cref="CellRect"/> clipped to <paramref name="map"/>.
    /// </summary>
    public static CellRect GetVisibleRect(Map map)
    {
      return Find.CameraDriver.CurrentViewRect.ClipInsideMap(map);
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> inside the camera's visible area
    /// using a mutation-safe snapshot.
    /// </summary>
    public static void ForEachVisibleThing(Map map, Action<Thing> visitor)
    {
      ForEachThingInCells(map, GetVisibleRect(map), visitor);
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> inside the Home area
    /// using a mutation-safe snapshot.
    /// </summary>
    public static void ForEachHomeAreaThing(Map map, Action<Thing> visitor)
    {
      Area_Home? home = map.areaManager?.Home;
      if (home == null)
      {
        return;
      }
      ForEachThingInCells(map, home.ActiveCells, visitor);
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> on <paramref name="map"/>
    /// over a snapshot to tolerate designation/forbid mutations safely.
    /// </summary>
    public static void ForEachMapThing(Map map, Action<Thing> visitor)
    {
      VisitUnfoggedSnapshot(map, map.listerThings.AllThings, visitor);
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> in RimWorld's indexed
    /// <paramref name="group"/> bucket over a mutation-safe snapshot, avoiding
    /// full-map scans over unrelated things.
    /// </summary>
    public static void ForEachMapThingInGroup(
      Map map,
      ThingRequestGroup group,
      Action<Thing> visitor)
    {
      VisitUnfoggedSnapshot(map, map.listerThings.ThingsInGroup(group), visitor);
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Pawn"/> on <paramref name="map"/>
    /// over a mutation-safe snapshot.
    /// </summary>
    public static void ForEachSpawnedPawn(Map map, Action<Thing> visitor)
    {
      IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
      var snapshot = new List<Thing>(pawns.Count);
      for (int i = 0; i < pawns.Count; i++)
      {
        Pawn p = pawns[i];
        if (p.Spawned && !p.Position.Fogged(map))
        {
          snapshot.Add(p);
        }
      }

      for (int i = 0; i < snapshot.Count; i++)
      {
        visitor(snapshot[i]);
      }
    }

    /// <summary>
    /// Applies <paramref name="designator"/> to all matching things in the chosen scope
    /// and returns the number of designated targets.
    /// </summary>
    public static int DesignateInScope(
      Map map,
      Designator designator,
      Action<Map, Action<Thing>> scopeEnumerator,
      Func<Thing, bool>? extraFilter = null)
    {
      int count = 0;
      scopeEnumerator(map, thing =>
      {
        if (extraFilter != null && !extraFilter(thing))
        {
          return;
        }
        if (designator.CanDesignateThing(thing).Accepted)
        {
          designator.DesignateThing(thing);
          count++;
        }
      });
      return count;
    }

    private static void ForEachThingInCells(
      Map map,
      IEnumerable<IntVec3> cells,
      Action<Thing> visitor)
    {
      var seenIds = new HashSet<int>();
      var snapshot = new List<Thing>();

      foreach (IntVec3 cell in cells)
      {
        if (!cell.InBounds(map) || cell.Fogged(map))
        {
          continue;
        }
        List<Thing> things = cell.GetThingList(map);
        for (int i = 0; i < things.Count; i++)
        {
          Thing t = things[i];
          if (t.Spawned && seenIds.Add(t.thingIDNumber))
          {
            snapshot.Add(t);
          }
        }
      }

      for (int i = 0; i < snapshot.Count; i++)
      {
        visitor(snapshot[i]);
      }
    }

    private static void VisitUnfoggedSnapshot(
      Map map,
      List<Thing> source,
      Action<Thing> visitor)
    {
      var snapshot = new List<Thing>(source.Count);
      for (int i = 0; i < source.Count; i++)
      {
        Thing t = source[i];
        if (t.Spawned && !t.Position.Fogged(map))
        {
          snapshot.Add(t);
        }
      }

      for (int i = 0; i < snapshot.Count; i++)
      {
        visitor(snapshot[i]);
      }
    }
  }
}
