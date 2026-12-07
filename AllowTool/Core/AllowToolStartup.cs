using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Runs post-DefOf initialization hooks once RimWorld finishes loading defs.
  /// </summary>
  [StaticConstructorOnStartup]
  public static class AllowToolStartup
  {
    static AllowToolStartup()
    {
      WorkTypeVisibilityManager.ApplySettings();
    }
  }
}
