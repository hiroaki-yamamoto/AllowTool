using AllowTool.Context;
using HarmonyLib;
using Verse;

namespace AllowTool.Patches
{
  /// <summary>
  /// Injects enabled AllowTool reverse designators into RimWorld's
  /// <see cref="ReverseDesignatorDatabase"/>.
  /// </summary>
  [HarmonyPatch(typeof(ReverseDesignatorDatabase), "InitDesignators")]
  public static class ReverseDesignatorPatches
  {
    [HarmonyPostfix]
    public static void InitDesignators_Postfix(ReverseDesignatorDatabase __instance)
    {
      ReverseDesignatorInjector.InjectInto(__instance.AllDesignators);
    }
  }
}
