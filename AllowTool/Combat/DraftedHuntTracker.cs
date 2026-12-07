using System.Collections.Generic;
using Verse;

namespace AllowTool.Combat
{
  /// <summary>
  /// Tracks which pawns on a specific <see cref="Map"/> have Drafted Hunt enabled,
  /// synchronized for thread safety and persisted with Scribe.
  /// </summary>
  public sealed class DraftedHuntTracker : IExposable
  {
    private readonly object _gate = new object();
    private HashSet<int> _enabledPawnIds = new HashSet<int>();

    /// <summary>Gets the number of tracked pawn IDs.</summary>
    public int Count
    {
      get
      {
        lock (_gate)
        {
          return _enabledPawnIds.Count;
        }
      }
    }

    /// <summary>
    /// Returns <c>true</c> if <paramref name="pawn"/> currently has Drafted Hunt enabled.
    /// </summary>
    public bool IsEnabled(Pawn? pawn)
    {
      if (pawn == null)
      {
        return false;
      }
      lock (_gate)
      {
        return _enabledPawnIds.Contains(pawn.thingIDNumber);
      }
    }

    /// <summary>
    /// Toggles Drafted Hunt state for <paramref name="pawn"/>.
    /// </summary>
    public void SetEnabled(Pawn pawn, bool enabled)
    {
      if (pawn == null)
      {
        return;
      }
      lock (_gate)
      {
        if (enabled)
        {
          _enabledPawnIds.Add(pawn.thingIDNumber);
        }
        else
        {
          _enabledPawnIds.Remove(pawn.thingIDNumber);
        }
      }
    }

    /// <summary>
    /// Copies tracked pawn IDs into <paramref name="buffer"/> to avoid per-tick
    /// heap allocations when iterating.
    /// </summary>
    public void CopyIdsTo(List<int> buffer)
    {
      buffer.Clear();
      lock (_gate)
      {
        foreach (int id in _enabledPawnIds)
        {
          buffer.Add(id);
        }
      }
    }

    /// <summary>
    /// Removes stale pawn IDs that are no longer spawned or drafted on <paramref name="map"/>.
    /// </summary>
    public void RemoveId(int pawnId)
    {
      lock (_gate)
      {
        _enabledPawnIds.Remove(pawnId);
      }
    }

    /// <inheritdoc />
    public void ExposeData()
    {
      lock (_gate)
      {
        Scribe_Collections.Look(ref _enabledPawnIds, "draftedHuntPawnIds", LookMode.Value);
        if (_enabledPawnIds == null)
        {
          _enabledPawnIds = new HashSet<int>();
        }
      }
    }
  }
}
