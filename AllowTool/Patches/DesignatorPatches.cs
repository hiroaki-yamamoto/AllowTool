using System.Runtime.CompilerServices;
using AllowTool.Context;
using AllowTool.Core;
using AllowTool.Designators;
using AllowTool.Logic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace AllowTool.Patches
{
  /// <summary>
  /// Harmony patches on <see cref="Designator"/> for right-click context menus,
  /// corner mouse badges, and Shift-click reverse designator tool pickup.
  /// </summary>
  [HarmonyPatch(typeof(Designator))]
  public static class DesignatorPatches
  {
    private static readonly ConditionalWeakTable<FloatMenuOption, object> _contextOptions =
      new ConditionalWeakTable<FloatMenuOption, object>();

    private static readonly ConditionalWeakTable<Gizmo, Designator> _reverseGizmoDesignators =
      new ConditionalWeakTable<Gizmo, Designator>();

    private static readonly object _marker = new object();

    /// <summary>
    /// Returns whether <paramref name="option"/> was created by AllowTool's
    /// designator context menu builder.
    /// </summary>
    public static bool IsAllowToolContextOption(FloatMenuOption? option)
    {
      return option != null && _contextOptions.TryGetValue(option, out _);
    }

    internal static bool TryGetReverseDesignator(
      Gizmo? gizmo,
      out Designator? designator)
    {
      if (gizmo == null)
      {
        designator = null;
        return false;
      }

      return _reverseGizmoDesignators.TryGetValue(gizmo, out designator);
    }

    internal static void AppendContextOptions(
      Designator designator,
      ref IEnumerable<FloatMenuOption> options)
    {
      if (!ContextActionRegistry.HasEnabledActions(designator))
      {
        return;
      }

      options = ContextMenuOptionMerger.AppendAndMark(
        options,
        ContextActionExecutor.BuildFloatMenuOptions(designator),
        static opt => _contextOptions.AddOrUpdate(opt, _marker));
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(Designator.RightClickFloatMenuOptions), MethodType.Getter)]
    public static void RightClickFloatMenuOptions_Postfix(
      Designator __instance,
      ref IEnumerable<FloatMenuOption> __result)
    {
      AppendContextOptions(__instance, ref __result);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(Designator.GizmoOnGUI))]
    public static void GizmoOnGUI_Postfix(
      Designator __instance,
      Vector2 topLeft,
      float maxWidth)
    {
      DesignatorBadgeRenderer.DrawBadgeIfApplicable(
        __instance, topLeft, __instance.GetWidth(maxWidth));
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(Designator.CreateReverseDesignationGizmo))]
    public static void CreateReverseDesignationGizmo_Postfix(
      Designator __instance,
      ref Command_Action __result)
    {
      if (__result == null)
      {
        return;
      }

      if (__instance is Designator_SelectSimilar)
      {
        _reverseGizmoDesignators.AddOrUpdate(__result, __instance);
      }

      if (!AllowToolMod.SettingsData.EnableShiftClickToolPickup)
      {
        return;
      }

      Action? originalAction = __result.action;
      __result.action = () =>
      {
        if (ModifierKeys.IsShiftHeld())
        {
          Designator target =
            ToolRegistry.FindOrdersDesignator(__instance.GetType()) ?? __instance;
          Find.DesignatorManager.Select(target);
          target.Selected();
          return;
        }
        originalAction?.Invoke();
      };
    }
  }
}
