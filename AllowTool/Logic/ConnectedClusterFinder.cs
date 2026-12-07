using System;
using System.Collections.Generic;

namespace AllowTool.Logic
{
  /// <summary>
  /// Immutable 2D integer grid coordinate used by pure graph algorithms.
  /// </summary>
  public readonly struct GridCoord : IEquatable<GridCoord>
  {
    /// <summary>Gets the X coordinate.</summary>
    public int X { get; }

    /// <summary>Gets the Z coordinate.</summary>
    public int Z { get; }

    /// <summary>
    /// Initializes a new <see cref="GridCoord"/>.
    /// </summary>
    /// <param name="x">X coordinate.</param>
    /// <param name="z">Z coordinate.</param>
    public GridCoord(int x, int z)
    {
      X = x;
      Z = z;
    }

    /// <inheritdoc />
    public bool Equals(GridCoord other) => X == other.X && Z == other.Z;

    /// <inheritdoc />
    public override bool Equals(object? obj) =>
      obj is GridCoord other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(X, Z);

    /// <summary>Equality operator.</summary>
    public static bool operator ==(GridCoord left, GridCoord right) =>
      left.Equals(right);

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(GridCoord left, GridCoord right) =>
      !left.Equals(right);

    /// <inheritdoc />
    public override string ToString() => $"({X}, {Z})";
  }

  /// <summary>
  /// Iterative, complexity-bounded breadth-first cluster finder for connected
  /// grid regions such as connected ore veins.
  /// </summary>
  public static class ConnectedClusterFinder
  {
    private static readonly (int dx, int dz)[] CardinalOffsets =
    {
      (1, 0), (-1, 0), (0, 1), (0, -1)
    };

    private static readonly (int dx, int dz)[] EightWayOffsets =
    {
      (1, 0), (-1, 0), (0, 1), (0, -1),
      (1, 1), (1, -1), (-1, 1), (-1, -1)
    };

    /// <summary>
    /// Finds connected cells starting from <paramref name="seeds"/> that satisfy
    /// <paramref name="isMatch"/>, using iterative BFS capped at <paramref name="maxCells"/>.
    /// Time and space complexity are bounded by $O(\min(V, \text{maxCells}))$.
    /// </summary>
    /// <param name="seeds">Starting seed coordinates.</param>
    /// <param name="isMatch">Predicate checking whether a coordinate belongs to the cluster.</param>
    /// <param name="maxCells">Maximum number of cells to collect before stopping.</param>
    /// <param name="includeDiagonals">Whether to expand 8-way diagonals in addition to 4-way cardinal neighbors.</param>
    /// <returns>Ordered list of discovered coordinates matching <paramref name="isMatch"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="seeds"/> or <paramref name="isMatch"/> is <c>null</c>.
    /// </exception>
    public static List<GridCoord> FindCluster(
      IEnumerable<GridCoord> seeds,
      Func<GridCoord, bool> isMatch,
      int maxCells,
      bool includeDiagonals = true)
    {
      if (seeds == null)
      {
        throw new ArgumentNullException(nameof(seeds));
      }
      if (isMatch == null)
      {
        throw new ArgumentNullException(nameof(isMatch));
      }

      var result = new List<GridCoord>();
      if (maxCells <= 0)
      {
        return result;
      }

      var visited = new HashSet<GridCoord>();
      var queue = new Queue<GridCoord>();
      var offsets = includeDiagonals ? EightWayOffsets : CardinalOffsets;

      foreach (GridCoord seed in seeds)
      {
        if (result.Count >= maxCells)
        {
          return result;
        }
        if (visited.Add(seed) && isMatch(seed))
        {
          result.Add(seed);
          queue.Enqueue(seed);
        }
      }

      while (queue.Count > 0 && result.Count < maxCells)
      {
        GridCoord current = queue.Dequeue();
        for (int i = 0; i < offsets.Length; i++)
        {
          var (dx, dz) = offsets[i];
          var next = new GridCoord(current.X + dx, current.Z + dz);
          if (!visited.Add(next))
          {
            continue;
          }
          if (!isMatch(next))
          {
            continue;
          }
          result.Add(next);
          if (result.Count >= maxCells)
          {
            return result;
          }
          queue.Enqueue(next);
        }
      }

      return result;
    }
  }
}
