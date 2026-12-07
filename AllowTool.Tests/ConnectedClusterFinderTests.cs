using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class ConnectedClusterFinderTests
  {
    [Fact]
    public void FindCluster_FourWayVsEightWay_DistinguishesDiagonalBridges()
    {
      var clusterCells = new HashSet<GridCoord>
      {
        new GridCoord(0, 0),
        new GridCoord(1, 0),
        new GridCoord(2, 1), // diagonal bridge from (1, 0)
        new GridCoord(3, 1),
      };

      var fourWay = ConnectedClusterFinder.FindCluster(
        new[] { new GridCoord(0, 0) },
        clusterCells.Contains,
        maxCells: 100,
        includeDiagonals: false);

      var eightWay = ConnectedClusterFinder.FindCluster(
        new[] { new GridCoord(0, 0) },
        clusterCells.Contains,
        maxCells: 100,
        includeDiagonals: true);

      Assert.Equal(2, fourWay.Count);
      Assert.Equal(4, eightWay.Count);
    }

    [Fact]
    public void FindCluster_HandlesCyclesWithoutDuplicates()
    {
      var ring = new HashSet<GridCoord>();
      for (int x = 0; x < 4; x++)
      {
        for (int z = 0; z < 4; z++)
        {
          ring.Add(new GridCoord(x, z));
        }
      }

      var found = ConnectedClusterFinder.FindCluster(
        new[] { new GridCoord(0, 0), new GridCoord(1, 1) },
        ring.Contains,
        maxCells: 500,
        includeDiagonals: true);

      Assert.Equal(16, found.Count);
      Assert.Equal(16, new HashSet<GridCoord>(found).Count);
    }

    [Fact]
    public void FindCluster_StopsAtMaxCellsCap()
    {
      var found = ConnectedClusterFinder.FindCluster(
        new[] { new GridCoord(0, 0) },
        c => c.X >= 0 && c.X < 50 && c.Z >= 0 && c.Z < 50,
        maxCells: 25,
        includeDiagonals: true);

      Assert.Equal(25, found.Count);
    }

    [Fact]
    public void FindCluster_ZeroMaxCells_ReturnsEmpty()
    {
      var found = ConnectedClusterFinder.FindCluster(
        new[] { new GridCoord(0, 0) },
        _ => true,
        maxCells: 0);

      Assert.Empty(found);
    }

    [Fact]
    public void FindCluster_NullArguments_ThrowArgumentNullException()
    {
      Assert.Throws<ArgumentNullException>(() =>
        ConnectedClusterFinder.FindCluster(null!, _ => true, maxCells: 10));
      Assert.Throws<ArgumentNullException>(() =>
        ConnectedClusterFinder.FindCluster(Array.Empty<GridCoord>(), null!, maxCells: 10));
    }

    [Fact]
    public void GridCoord_EqualityAndFormatting_BehaveConsistently()
    {
      var a = new GridCoord(3, -5);
      var b = new GridCoord(3, -5);
      var c = new GridCoord(3, 5);

      Assert.True(a == b);
      Assert.True(a != c);
      Assert.Equal(a.GetHashCode(), b.GetHashCode());
      Assert.Equal("(3, -5)", a.ToString());
    }
  }
}
