using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AllowTool.Context;
using AllowTool.Core;
using HarmonyLib;
using RimWorld;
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

    private static readonly object _marker = new object();

    /// <summary>
    /// Returns whether <paramref name="option"/> was created by AllowTool's
    /// designator context menu builder.
    /// </summary>
    public static bool IsAllowToolContextOption(FloatMenuOption? option)
    {
      return option != null && _contextOptions.TryGetValue(option, out _);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(Designator.RightClickFloatMenuOptions), MethodType.Getter)]
    public static void RightClickFloatMenuOptions_Postfix(
      Designator __instance,
      ref IEnumerable<FloatMenuOption> __result)
    {
      if (!ContextActionRegistry.HasEnabledActions(__instance))
      {
        return;
      }

      var combined = new List<FloatMenuOption>();
      if (__result != null)
      {
        combined.AddRange(__result);
      }

      foreach (FloatMenuOption opt in ContextActionExecutor.BuildFloatMenuOptions(__instance))
      {
        _contextOptions.Add(opt, _marker);
        combined.Add(opt);
      }

      __result = combined;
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
      if (__result == null || !AllowToolMod.SettingsData.EnableShiftClickToolPickup)
      {
        return;
      }

      Action? originalAction = __result.action;
      __result.action = () =>
      {
        bool shift = Event.current?.shift == true ||
          Input.GetKey(KeyCode.LeftShift) ||
          Input.GetKey(KeyCode.RightShift);
        if (shift)
        {
          Designator target = FindMatchingOrdersTool(__instance) ?? __instance;
          Find.DesignatorManager.Select(target);
          target.Selected();
          return;
        }
        originalAction?.Invoke();
      };
    }

    private static Designator? FindMatchingOrdersTool(Designator reverse)
    {
      DesignationCategoryDef? orders = AllowToolDefOf.Orders;
      if (orders == null)
      {
        return null;
      }
      Type reverseType = reverse.GetType();
      List<Designator> all = orders.AllResolvedDesignators;
      for (int i = 0; i < all.Count; i++)
      {
        if (all[i].GetType() == reverseType)
        {
          return all[i];
        }
      }
      return null;
    }
  }
}
