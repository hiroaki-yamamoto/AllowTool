using System;

namespace AllowTool.Logic
{
  /// <summary>
  /// Pure geometric grid calculator for Strip Mine shaft placement.
  /// Thread-safe and stateless.
  /// </summary>
  public static class StripMinePatternCalculator
  {
    /// <summary>
    /// Clamps a grid spacing pitch into the valid inclusive range [2, 10].
    /// </summary>
    /// <param name="spacing">Requested grid pitch (pillar width + 1).</param>
    /// <returns>Clamped grid pitch between 2 and 10.</returns>
    public static int ClampSpacing(int spacing)
    {
      if (spacing < AllowToolSettingsData.MinStripMineSpacing)
      {
        return AllowToolSettingsData.MinStripMineSpacing;
      }
      if (spacing > AllowToolSettingsData.MaxStripMineSpacing)
      {
        return AllowToolSettingsData.MaxStripMineSpacing;
      }
      return spacing;
    }

    /// <summary>
    /// Determines whether cell <paramref name="x"/>, <paramref name="z"/>
    /// lies on a mine shaft line for the given spacing and origin mode.
    /// </summary>
    /// <param name="x">Target cell X coordinate.</param>
    /// <param name="z">Target cell Z coordinate.</param>
    /// <param name="originX">Drag anchor cell X coordinate.</param>
    /// <param name="originZ">Drag anchor cell Z coordinate.</param>
    /// <param name="spacingX">Horizontal pitch along X (clamped to [2, 10]).</param>
    /// <param name="spacingZ">Vertical pitch along Z (clamped to [2, 10]).</param>
    /// <param name="variableOffset">
    /// If <c>true</c>, anchors the grid to (<paramref name="originX"/>, <paramref name="originZ"/>);
    /// otherwise anchors to world origin (0, 0).
    /// </param>
    /// <returns><c>true</c> if the cell should be designated for mining.</returns>
    public static bool ShouldMineCell(
      int x,
      int z,
      int originX,
      int originZ,
      int spacingX,
      int spacingZ,
      bool variableOffset)
    {
      int sx = ClampSpacing(spacingX);
      int sz = ClampSpacing(spacingZ);
      int dx = variableOffset ? x - originX : x;
      int dz = variableOffset ? z - originZ : z;
      return PositiveMod(dx, sx) == 0 || PositiveMod(dz, sz) == 0;
    }

    private static int PositiveMod(int value, int modulus)
    {
      int rem = value % modulus;
      return rem < 0 ? rem + modulus : rem;
    }
  }
}
