using RimWorld;
using Verse;
using Verse.AI;

namespace AllowTool.Work
{
  /// <summary>
  /// Optional soft-interop bridge for the Pick Up And Haul mod without
  /// taking a compile-time or runtime assembly dependency.
  /// </summary>
  public static class PickUpAndHaulBridge
  {
    private static readonly object _lookupGate = new object();
    private static volatile bool _checked;
    private static WorkGiver_Scanner? _puahScanner;

    /// <summary>
    /// Attempts to create an inventory-assisted haul job if Pick Up And Haul is active,
    /// returning <c>null</c> if unavailable or inapplicable.
    /// </summary>
    public static Job? TryCreateUrgentHaulJob(Pawn pawn, Thing thing, bool forced)
    {
      WorkGiver_Scanner? scanner = GetScanner();
      if (scanner == null)
      {
        return null;
      }

      if (!scanner.HasJobOnThing(pawn, thing, forced))
      {
        return null;
      }

      return scanner.JobOnThing(pawn, thing, forced);
    }

    private static WorkGiver_Scanner? GetScanner()
    {
      if (_checked)
      {
        return _puahScanner;
      }

      lock (_lookupGate)
      {
        if (!_checked)
        {
          WorkGiverDef? def = DefDatabase<WorkGiverDef>.GetNamedSilentFail("HaulToInventory");
          if (def?.Worker is WorkGiver_Scanner scanner)
          {
            _puahScanner = scanner;
          }
          _checked = true;
        }
        return _puahScanner;
      }
    }
  }
}
