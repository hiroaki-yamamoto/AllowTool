using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class SelectionMatcherTests
  {
    [Fact]
    public void SelectMatching_MatchesDefAndStuffAndMultiTemplates()
    {
      var steelWall = new SelectionMatcher.ItemTemplateKey("Wall", "Steel");
      var woodWall = new SelectionMatcher.ItemTemplateKey("Wall", "WoodLog");
      var silver = new SelectionMatcher.ItemTemplateKey("Silver", null);

      var templates = new[] { steelWall, silver };
      var candidates = new[]
      {
        new SelectionMatcher.Candidate<string>("w1", steelWall, 1, 1),
        new SelectionMatcher.Candidate<string>("w2", woodWall, 2, 2),
        new SelectionMatcher.Candidate<string>("s1", silver, 3, 3),
      };

      var result = SelectionMatcher.SelectMatching(
        templates, candidates, anchorX: 0, anchorZ: 0, limit: 80, bypassLimit: false);

      Assert.False(result.WasTruncated);
      Assert.Equal(2, result.TotalMatchingCount);
      Assert.Equal(new[] { "w1", "s1" }, result.Selected);
    }

    [Fact]
    public void SelectMatching_TruncatesClosestFirst_AndBypassIgnoresLimit()
    {
      var key = new SelectionMatcher.ItemTemplateKey("Steel", null);
      var templates = new[] { key };
      var candidates = new List<SelectionMatcher.Candidate<string>>
      {
        new SelectionMatcher.Candidate<string>("far", key, 100, 100),
        new SelectionMatcher.Candidate<string>("mid", key, 10, 0),
        new SelectionMatcher.Candidate<string>("near", key, 2, 1),
        new SelectionMatcher.Candidate<string>("zero", key, 0, 0),
      };

      var limited = SelectionMatcher.SelectMatching(
        templates, candidates, anchorX: 0, anchorZ: 0, limit: 2, bypassLimit: false);

      Assert.True(limited.WasTruncated);
      Assert.Equal(4, limited.TotalMatchingCount);
      Assert.Equal(new[] { "zero", "near" }, limited.Selected);

      var bypassed = SelectionMatcher.SelectMatching(
        templates, candidates, anchorX: 0, anchorZ: 0, limit: 2, bypassLimit: true);

      Assert.False(bypassed.WasTruncated);
      Assert.Equal(4, bypassed.Selected.Count);
    }

    [Fact]
    public void SelectMatching_ExactLimit_DoesNotTruncateAndPreservesOrder()
    {
      var key = new SelectionMatcher.ItemTemplateKey("WoodLog", null);
      var candidates = new[]
      {
        new SelectionMatcher.Candidate<string>("far", key, 50, 50),
        new SelectionMatcher.Candidate<string>("near", key, 1, 0),
      };

      var result = SelectionMatcher.SelectMatching(
        new[] { key }, candidates, anchorX: 0, anchorZ: 0, limit: 2, bypassLimit: false);

      Assert.False(result.WasTruncated);
      Assert.Equal(2, result.TotalMatchingCount);
      Assert.Equal(new[] { "far", "near" }, result.Selected);
    }

    [Fact]
    public void SelectMatching_EqualDistances_PreservesInputOrderDeterministically()
    {
      var key = new SelectionMatcher.ItemTemplateKey("Gold", null);
      var candidates = new[]
      {
        new SelectionMatcher.Candidate<string>("north", key, 0, 5),
        new SelectionMatcher.Candidate<string>("east", key, 5, 0),
        new SelectionMatcher.Candidate<string>("south", key, 0, -5),
        new SelectionMatcher.Candidate<string>("west", key, -5, 0),
      };

      var result = SelectionMatcher.SelectMatching(
        new[] { key }, candidates, anchorX: 0, anchorZ: 0, limit: 2, bypassLimit: false);

      Assert.True(result.WasTruncated);
      Assert.Equal(4, result.TotalMatchingCount);
      Assert.Equal(new[] { "north", "east" }, result.Selected);
    }

    [Fact]
    public void SelectMatching_LargePool_ReturnsExactKClosestInAscendingDistanceOrder()
    {
      var key = new SelectionMatcher.ItemTemplateKey("Steel", null);
      const int total = 2000;
      const int limit = 25;
      var candidates = new List<SelectionMatcher.Candidate<int>>(total);

      // Deterministic pseudo-shuffled coordinates around anchor (10, -10).
      for (int i = 0; i < total; i++)
      {
        int x = ((i * 73) % 201) - 100;
        int z = ((i * 137) % 201) - 100;
        candidates.Add(new SelectionMatcher.Candidate<int>(i, key, x, z));
      }

      var result = SelectionMatcher.SelectMatching(
        new[] { key }, candidates, anchorX: 10, anchorZ: -10, limit: limit, bypassLimit: false);

      var expected = candidates
        .Select((c, idx) => (c.Item, DistSq: (long)(c.X - 10) * (c.X - 10) + (long)(c.Z + 10) * (c.Z + 10), idx))
        .OrderBy(e => e.DistSq)
        .ThenBy(e => e.idx)
        .Take(limit)
        .Select(e => e.Item)
        .ToArray();

      Assert.True(result.WasTruncated);
      Assert.Equal(total, result.TotalMatchingCount);
      Assert.Equal(expected, result.Selected);
    }

    [Fact]
    public void SelectMatching_EmptyTemplatesOrNonPositiveLimit_ReturnsEmpty()
    {
      var key = new SelectionMatcher.ItemTemplateKey("Steel", null);
      var candidates = new[]
      {
        new SelectionMatcher.Candidate<string>("a", key, 0, 0),
      };

      var emptyTemplates = SelectionMatcher.SelectMatching(
        Array.Empty<SelectionMatcher.ItemTemplateKey>(),
        candidates, 0, 0, limit: 10, bypassLimit: false);
      Assert.Empty(emptyTemplates.Selected);
      Assert.False(emptyTemplates.WasTruncated);

      var zeroLimit = SelectionMatcher.SelectMatching(
        new[] { key }, candidates, 0, 0, limit: 0, bypassLimit: false);
      Assert.Empty(zeroLimit.Selected);
      Assert.False(zeroLimit.WasTruncated);
    }

    [Fact]
    public void SelectMatching_NullArguments_ThrowArgumentNullException()
    {
      var key = new SelectionMatcher.ItemTemplateKey("Steel", null);

      Assert.Throws<ArgumentNullException>(() =>
        SelectionMatcher.SelectMatching<string>(
          null!, Array.Empty<SelectionMatcher.Candidate<string>>(), 0, 0, 10, false));
      Assert.Throws<ArgumentNullException>(() =>
        SelectionMatcher.SelectMatching<string>(
          new[] { key }, null!, 0, 0, 10, false));
    }
  }
}
