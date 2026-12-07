using System;
using System.Collections.Generic;

namespace AllowTool.Logic
{
  /// <summary>
  /// Pure template-matching and closest-first truncation helper for Select Similar.
  /// </summary>
  public static class SelectionMatcher
  {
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
    /// Only sorts by squared distance to (<paramref name="anchorX"/>, <paramref name="anchorZ"/>)
    /// when matches exceed <paramref name="limit"/> and <paramref name="bypassLimit"/> is false.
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

      var matched = new List<Candidate<T>>();
      foreach (Candidate<T> candidate in candidates)
      {
        if (templateSet.Contains(candidate.Key))
        {
          matched.Add(candidate);
        }
      }

      int totalMatches = matched.Count;
      if (bypassLimit || totalMatches <= limit)
      {
        var all = new List<T>(totalMatches);
        for (int i = 0; i < totalMatches; i++)
        {
          all.Add(matched[i].Item);
        }
        return new MatchResult<T>(all, totalMatches, false);
      }

      // Only sort when truncation is actually needed.
      matched.Sort((a, b) =>
      {
        long dax = (long)a.X - anchorX;
        long daz = (long)a.Z - anchorZ;
        long dbx = (long)b.X - anchorX;
        long dbz = (long)b.Z - anchorZ;
        long distA = dax * dax + daz * daz;
        long distB = dbx * dbx + dbz * dbz;
        return distA.CompareTo(distB);
      });

      var truncated = new List<T>(limit);
      for (int i = 0; i < limit; i++)
      {
        truncated.Add(matched[i].Item);
      }
      return new MatchResult<T>(truncated, totalMatches, true);
    }
  }
}
