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
    /// <param name="pawn">Pawn to check.</param>
    /// <returns><c>true</c> if tracked as enabled; otherwise <c>false</c>.</returns>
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
    /// <param name="pawn">Target pawn.</param>
    /// <param name="enabled">Desired Drafted Hunt state.</param>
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
    /// <param name="buffer">Destination list cleared and populated with tracked IDs.</param>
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
    /// Removes a stale pawn identifier that is no longer spawned or drafted.
    /// </summary>
    /// <param name="pawnId">Pawn <see cref="Thing.thingIDNumber"/> to remove.</param>
    public void RemoveId(int pawnId)
    {
      lock (_gate)
      {
        _enabledPawnIds.Remove(pawnId);
      }
    }

    /// <summary>
    /// Retains only tracked identifiers that are present in <paramref name="validIds"/>,
    /// pruning despawned, dead, or undrafted entries in $O(H)$ time.
    /// </summary>
    /// <param name="validIds">Set of currently valid drafted colonist IDs.</param>
    public void RetainOnly(HashSet<int> validIds)
    {
      lock (_gate)
      {
        _enabledPawnIds.IntersectWith(validIds);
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
