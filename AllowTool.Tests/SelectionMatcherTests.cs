using System.Collections.Generic;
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
  }
}
