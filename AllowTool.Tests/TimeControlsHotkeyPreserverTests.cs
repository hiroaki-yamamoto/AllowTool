using System;
using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class TimeControlsHotkeyPreserverTests
  {
    [Fact]
    public void ShouldPreserveOnConsume_ReturnsFalseWithoutCallingPredicateWhenNotKeyDown()
    {
      bool called = false;

      bool result = TimeControlsHotkeyPreserver.ShouldPreserveOnConsume(
        isKeyDown: false,
        () =>
        {
          called = true;
          return true;
        });

      Assert.False(result);
      Assert.False(called);
    }

    [Fact]
    public void ShouldPreserveOnConsume_ReturnsTrueWhenKeyDownAndHotkeyActive()
    {
      bool result = TimeControlsHotkeyPreserver.ShouldPreserveOnConsume(
        isKeyDown: true,
        () => true);

      Assert.True(result);
    }

    [Fact]
    public void ShouldPreserveOnConsume_ReturnsFalseWhenKeyDownAndHotkeyInactive()
    {
      bool result = TimeControlsHotkeyPreserver.ShouldPreserveOnConsume(
        isKeyDown: true,
        () => false);

      Assert.False(result);
    }

    [Fact]
    public void ShouldPreserveOnConsume_ThrowsOnNullPredicate()
    {
      Assert.Throws<ArgumentNullException>(() =>
        TimeControlsHotkeyPreserver.ShouldPreserveOnConsume(true, null!));
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void ShouldRestoreKeyDown_MatchesExpectedTruthTable(
      bool shouldPreserve,
      bool isEventUsed,
      bool expected)
    {
      bool actual = TimeControlsHotkeyPreserver.ShouldRestoreKeyDown(
        shouldPreserve,
        isEventUsed);

      Assert.Equal(expected, actual);
    }
  }
}
