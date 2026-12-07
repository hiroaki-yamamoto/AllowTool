namespace AllowTool.Logic
{
  /// <summary>
  /// Pure template-matching and closest-first truncation helper for Select Similar.
  /// Thread-safe and stateless.
  /// </summary>
  public static class SelectionMatcher
  {
    private sealed class FarthestFirstComparer : IComparer<(long DistSq, int Order)>
    {
      public static readonly FarthestFirstComparer Instance = new FarthestFirstComparer();

      public int Compare((long DistSq, int Order) x, (long DistSq, int Order) y)
      {
        int distCmp = y.DistSq.CompareTo(x.DistSq);
        return distCmp != 0 ? distCmp : y.Order.CompareTo(x.Order);
      }
    }

    private sealed class NearestFirstComparer : IComparer<(long DistSq, int Order)>
    {
      public static readonly NearestFirstComparer Instance = new NearestFirstComparer();

      public int Compare((long DistSq, int Order) x, (long DistSq, int Order) y)
      {
        int distCmp = x.DistSq.CompareTo(y.DistSq);
        return distCmp != 0 ? distCmp : x.Order.CompareTo(y.Order);
      }
    }

    /// <summary>
    /// Represents an item template key composed of a definition identifier and
    /// an optional material/stuff identifier.
    /// </summary>
    public readonly struct ItemTemplateKey : IEquatable<ItemTemplateKey>
    {
      /// <summary>Gets the primary definition key.</summary>
      public string DefKey { get; }

      /// <summary>Gets the optional stuff/material key.</summary>
      public string? StuffKey { get; }

      /// <summary>
      /// Initializes a new <see cref="ItemTemplateKey"/>.
      /// </summary>
      /// <param name="defKey">Primary definition key.</param>
      /// <param name="stuffKey">Optional stuff/material key.</param>
      /// <exception cref="ArgumentNullException">Thrown if <paramref name="defKey"/> is null.</exception>
      public ItemTemplateKey(string defKey, string? stuffKey)
      {
        DefKey = defKey ?? throw new ArgumentNullException(nameof(defKey));
        StuffKey = stuffKey;
      }

      /// <inheritdoc />
      public bool Equals(ItemTemplateKey other) =>
        string.Equals(DefKey, other.DefKey, StringComparison.Ordinal) &&
        string.Equals(StuffKey, other.StuffKey, StringComparison.Ordinal);

      /// <inheritdoc />
      public override bool Equals(object? obj) =>
        obj is ItemTemplateKey other && Equals(other);

      /// <inheritdoc />
      public override int GetHashCode() =>
        HashCode.Combine(
          StringComparer.Ordinal.GetHashCode(DefKey),
          StuffKey == null ? 0 : StringComparer.Ordinal.GetHashCode(StuffKey));

      /// <summary>Equality operator.</summary>
      public static bool operator ==(ItemTemplateKey left, ItemTemplateKey right) =>
        left.Equals(right);

      /// <summary>Inequality operator.</summary>
      public static bool operator !=(ItemTemplateKey left, ItemTemplateKey right) =>
        !left.Equals(right);
    }

    /// <summary>
    /// Represents a candidate item with its template key and 2D coordinates.
    /// </summary>
    /// <typeparam name="T">Underlying item payload type.</typeparam>
    public readonly struct Candidate<T>
    {
      /// <summary>Gets the underlying item reference.</summary>
      public T Item { get; }

      /// <summary>Gets the item's template key.</summary>
      public ItemTemplateKey Key { get; }

      /// <summary>Gets the item's X coordinate.</summary>
      public int X { get; }

      /// <summary>Gets the item's Z coordinate.</summary>
      public int Z { get; }

      /// <summary>
      /// Initializes a new candidate descriptor.
      /// </summary>
      /// <param name="item">Item payload.</param>
      /// <param name="key">Template key.</param>
      /// <param name="x">Cell X coordinate.</param>
      /// <param name="z">Cell Z coordinate.</param>
      public Candidate(T item, ItemTemplateKey key, int x, int z)
      {
        Item = item;
        Key = key;
        X = x;
        Z = z;
      }
    }

    /// <summary>
    /// Result of filtering and optionally truncating candidates against templates.
    /// </summary>
    /// <typeparam name="T">Underlying item payload type.</typeparam>
    public sealed class MatchResult<T>
    {
      /// <summary>Gets the selected items.</summary>
      public IReadOnlyList<T> Selected { get; }

      /// <summary>Gets the total number of matching candidates prior to truncation.</summary>
      public int TotalMatchingCount { get; }

      /// <summary>Gets whether selection was truncated by the selection limit.</summary>
      public bool WasTruncated { get; }

      /// <summary>
      /// Initializes a new <see cref="MatchResult{T}"/>.
      /// </summary>
      /// <param name="selected">Selected items.</param>
      /// <param name="totalMatchingCount">Total matching candidates before limit.</param>
      /// <param name="wasTruncated">True when truncated to the limit.</param>
      public MatchResult(
        IReadOnlyList<T> selected,
        int totalMatchingCount,
        bool wasTruncated)
      {
        Selected = selected;
        TotalMatchingCount = totalMatchingCount;
        WasTruncated = wasTruncated;
      }
    }

    /// <summary>
    /// Filters <paramref name="candidates"/> matching any key in <paramref name="templates"/>.
    /// When <paramref name="bypassLimit"/> is <c>false</c> and matches exceed
    /// <paramref name="limit"/> (<c>K</c>), selects the <c>K</c> closest candidates to
    /// (<paramref name="anchorX"/>, <paramref name="anchorZ"/>) in $O(M \log K)$ time and
    /// $O(K)$ space using a bounded max-heap instead of sorting all $M$ matches.
    /// </summary>
    /// <typeparam name="T">Candidate item type.</typeparam>
    /// <param name="templates">Allowed template keys.</param>
    /// <param name="candidates">Candidate pool to filter.</param>
    /// <param name="anchorX">Anchor X coordinate for closest-first truncation.</param>
    /// <param name="anchorZ">Anchor Z coordinate for closest-first truncation.</param>
    /// <param name="limit">Maximum items to return when not bypassing.</param>
    /// <param name="bypassLimit">If <c>true</c>, ignores <paramref name="limit"/>.</param>
    /// <returns>A <see cref="MatchResult{T}"/> describing selected items and truncation.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="templates"/> or <paramref name="candidates"/> is null.
    /// </exception>
    public static MatchResult<T> SelectMatching<T>(
      IReadOnlyCollection<ItemTemplateKey> templates,
      IEnumerable<Candidate<T>> candidates,
      int anchorX,
      int anchorZ,
      int limit,
      bool bypassLimit)
    {
      if (templates == null)
      {
        throw new ArgumentNullException(nameof(templates));
      }
      if (candidates == null)
      {
        throw new ArgumentNullException(nameof(candidates));
      }

      if (templates.Count == 0 || (!bypassLimit && limit <= 0))
      {
        return new MatchResult<T>(Array.Empty<T>(), 0, false);
      }

      var templateSet = templates as HashSet<ItemTemplateKey>
        ?? new HashSet<ItemTemplateKey>(templates);

      if (bypassLimit)
      {
        var all = new List<T>();
        foreach (Candidate<T> candidate in candidates)
        {
          if (templateSet.Contains(candidate.Key))
          {
            all.Add(candidate.Item);
          }
        }
        return new MatchResult<T>(all, all.Count, false);
      }

      // Collect up to `limit` items in input order first; only allocate the
      // bounded max-heap if matches actually exceed `limit`.
      var initialMatches = new List<Candidate<T>>(limit);
      PriorityQueue<(T Item, long DistSq, int Order), (long DistSq, int Order)>? maxHeap = null;
      int totalMatches = 0;

      foreach (Candidate<T> candidate in candidates)
      {
        if (!templateSet.Contains(candidate.Key))
        {
          continue;
        }

        int order = totalMatches++;
        if (maxHeap == null)
        {
          if (initialMatches.Count < limit)
          {
            initialMatches.Add(candidate);
            continue;
          }

          maxHeap = new PriorityQueue<(T Item, long DistSq, int Order), (long DistSq, int Order)>(
            limit,
            FarthestFirstComparer.Instance);
          for (int i = 0; i < initialMatches.Count; i++)
          {
            Candidate<T> existing = initialMatches[i];
            long distSq = ComputeDistanceSquared(existing.X, existing.Z, anchorX, anchorZ);
            maxHeap.Enqueue((existing.Item, distSq, i), (distSq, i));
          }
          initialMatches.Clear();
        }

        long candidateDistSq = ComputeDistanceSquared(candidate.X, candidate.Z, anchorX, anchorZ);
        var priority = (candidateDistSq, order);
        if (maxHeap.TryPeek(out _, out var farthestPriority) &&
            NearestFirstComparer.Instance.Compare(priority, farthestPriority) < 0)
        {
          maxHeap.DequeueEnqueue((candidate.Item, candidateDistSq, order), priority);
        }
      }

      if (maxHeap == null)
      {
        var selected = new List<T>(initialMatches.Count);
        for (int i = 0; i < initialMatches.Count; i++)
        {
          selected.Add(initialMatches[i].Item);
        }
        return new MatchResult<T>(selected, totalMatches, false);
      }

      // Dequeuing from a max-heap yields farthest-to-nearest; reverse into closest-first order.
      var closest = new T[maxHeap.Count];
      for (int i = closest.Length - 1; i >= 0; i--)
      {
        closest[i] = maxHeap.Dequeue().Item;
      }
      return new MatchResult<T>(closest, totalMatches, true);
    }

    private static long ComputeDistanceSquared(int x, int z, int anchorX, int anchorZ)
    {
      long dx = (long)x - anchorX;
      long dz = (long)z - anchorZ;
      return dx * dx + dz * dz;
    }
  }
}
