using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class ContextMenuOptionMergerTests
  {
    [Fact]
    public void AppendAndMark_PreservesExistingOrderThenAppendsAndMarksAdditions()
    {
      var existing = new[] { "VanillaA", "VanillaB" };
      var additions = new[] { "Map", "Visible", "Home" };
      var marked = new List<string>();

      List<string> merged = ContextMenuOptionMerger.AppendAndMark(
        existing,
        additions,
        marked.Add);

      Assert.Equal(new[] { "VanillaA", "VanillaB", "Map", "Visible", "Home" }, merged);
      Assert.Equal(additions, marked);
    }

    [Fact]
    public void AppendAndMark_HandlesNullExistingAndNullCallback()
    {
      var additions = new[] { "Map", "Visible", "Home" };

      List<string> merged = ContextMenuOptionMerger.AppendAndMark(
        existing: null,
        additions,
        onAdded: null);

      Assert.Equal(additions, merged);
    }

    [Fact]
    public void AppendAndMark_HandlesEmptyAdditions()
    {
      var existing = new[] { "VanillaA" };
      var marked = new List<string>();

      List<string> merged = ContextMenuOptionMerger.AppendAndMark(
        existing,
        Array.Empty<string>(),
        marked.Add);

      Assert.Equal(existing, merged);
      Assert.Empty(marked);
    }

    [Fact]
    public void AppendAndMark_ThrowsOnNullAdditions()
    {
      Assert.Throws<ArgumentNullException>(() =>
        ContextMenuOptionMerger.AppendAndMark(
          Array.Empty<string>(),
          null!));
    }
  }
}
