using AllowTool.Logic;
using Xunit;

namespace AllowTool.Tests
{
  public sealed class StripMinePatternCalculatorTests
  {
    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    [InlineData(5, 5)]
    [InlineData(10, 10)]
    [InlineData(15, 10)]
    public void ClampSpacing_RespectsBounds(int input, int expected)
    {
      Assert.Equal(expected, StripMinePatternCalculator.ClampSpacing(input));
    }

    [Fact]
    public void ShouldMineCell_VariableOffset_AnchorsToDragOrigin()
    {
      int originX = 11;
      int originZ = 17;
      int spacingX = 3;
      int spacingZ = 4;

      // Origin itself lies on both shaft lines.
      Assert.True(StripMinePatternCalculator.ShouldMineCell(
        11, 17, originX, originZ, spacingX, spacingZ, variableOffset: true));
      // One step along X and Z: neither axis hits mod 0.
      Assert.False(StripMinePatternCalculator.ShouldMineCell(
        12, 18, originX, originZ, spacingX, spacingZ, variableOffset: true));
      // Negative delta along X that wraps cleanly with positive modulo.
      Assert.True(StripMinePatternCalculator.ShouldMineCell(
        8, 18, originX, originZ, spacingX, spacingZ, variableOffset: true));
      // Negative delta along Z matching spacingZ=4.
      Assert.True(StripMinePatternCalculator.ShouldMineCell(
        12, 13, originX, originZ, spacingX, spacingZ, variableOffset: true));
    }

    [Fact]
    public void ShouldMineCell_FixedOffset_UsesWorldOrigin()
    {
      // Drag origin (11, 17) is ignored when variableOffset is false.
      Assert.True(StripMinePatternCalculator.ShouldMineCell(
        6, 5, originX: 11, originZ: 17, spacingX: 3, spacingZ: 4, variableOffset: false));
      Assert.False(StripMinePatternCalculator.ShouldMineCell(
        11, 17, originX: 11, originZ: 17, spacingX: 3, spacingZ: 4, variableOffset: false));
      // Negative world coordinates also align cleanly to 0-mod-spacing.
      Assert.True(StripMinePatternCalculator.ShouldMineCell(
        -3, -5, originX: 11, originZ: 17, spacingX: 3, spacingZ: 4, variableOffset: false));
    }
  }
}
