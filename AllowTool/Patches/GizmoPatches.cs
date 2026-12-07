using HarmonyLib;
using Verse;

namespace AllowTool.Patches
{
  /// <summary>
  /// Harmony patch on <see cref="Gizmo.RightClickFloatMenuOptions"/> exposing
  /// context menu actions on reverse designation <see cref="Command_Action"/> gizmos.
  /// </summary>
  [HarmonyPatch(typeof(Gizmo), nameof(Gizmo.RightClickFloatMenuOptions), MethodType.Getter)]
  public static class GizmoPatches
  {
    [HarmonyPostfix]
    public static void RightClickFloatMenuOptions_Postfix(
      Gizmo __instance,
      ref IEnumerable<FloatMenuOption> __result)
    {
      if (__instance is Command_Action &&
          DesignatorPatches.TryGetReverseDesignator(__instance, out Designator? designator) &&
          designator != null)
      {
        DesignatorPatches.AppendContextOptions(designator, ref __result);
      }
    }
  }
}
