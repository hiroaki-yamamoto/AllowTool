using RimWorld;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Protects sacred, ritual, and colony-linked trees from bulk harvest or cut operations.
  /// </summary>
  public static class SacredPlantFilter
  {
    private static readonly object _lookupGate = new object();
    private static ThingDef? _poluxTreeDef;
    private static volatile bool _poluxLookedUp;

    /// <summary>
    /// Determines whether <paramref name="thing"/> is a protected sacred or special tree
    /// (Anima, Gauranlen, Polux, Harbinger, Archean, or ritual/connection-linked plant).
    /// </summary>
    /// <param name="thing">Candidate plant or thing.</param>
    /// <returns><c>true</c> if the thing must be excluded from bulk harvest/cut.</returns>
    public static bool IsProtectedSacredPlant(Thing? thing)
    {
      if (thing is not Plant plant)
      {
        return false;
      }

      ThingDef def = plant.def;
      if (def == ThingDefOf.Plant_TreeAnima ||
          def == ThingDefOf.Plant_TreeGauranlen ||
          def == ThingDefOf.Plant_TreeHarbinger ||
          def == ThingDefOf.Plant_TreeArchean)
      {
        return true;
      }

      ThingDef? polux = GetPoluxTreeDef();
      if (polux != null && def == polux)
      {
        return true;
      }

      if (def.plant != null && def.plant.warnIfMarkedForCut)
      {
        return true;
      }

      return plant.TryGetComp<CompTreeConnection>() != null;
    }

    private static ThingDef? GetPoluxTreeDef()
    {
      if (_poluxLookedUp)
      {
        return _poluxTreeDef;
      }

      lock (_lookupGate)
      {
        if (!_poluxLookedUp)
        {
          _poluxTreeDef = DefDatabase<ThingDef>.GetNamedSilentFail("Plant_TreePolux");
          _poluxLookedUp = true;
        }
        return _poluxTreeDef;
      }
    }
  }
}
