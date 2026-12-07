using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AllowTool.Context
{
  /// <summary>
  /// Shared spatial scope traversal helpers for context menu actions,
  /// deduplicating multi-cell things without unnecessary full-map cell scans.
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
    /// Visits every un-fogged spawned <see cref="Thing"/> inside the camera's visible area.
    /// </summary>
    public static void ForEachVisibleThing(Map map, Action<Thing> visitor)
    {
      CellRect rect = GetVisibleRect(map);
      var seenIds = new HashSet<int>();
      foreach (IntVec3 cell in rect)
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
            visitor(t);
          }
        }
      }
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> inside the Home area.
    /// </summary>
    public static void ForEachHomeAreaThing(Map map, Action<Thing> visitor)
    {
      Area_Home? home = map.areaManager?.Home;
      if (home == null)
      {
        return;
      }

      var seenIds = new HashSet<int>();
      foreach (IntVec3 cell in home.ActiveCells)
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
            visitor(t);
          }
        }
      }
    }

    /// <summary>
    /// Visits every un-fogged spawned <see cref="Thing"/> on <paramref name="map"/>
    /// over a snapshot to tolerate designation/forbid mutations safely.
    /// </summary>
    public static void ForEachMapThing(Map map, Action<Thing> visitor)
    {
      List<Thing> all = map.listerThings.AllThings;
      var snapshot = new List<Thing>(all.Count);
      for (int i = 0; i < all.Count; i++)
      {
        Thing t = all[i];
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
  }
}
