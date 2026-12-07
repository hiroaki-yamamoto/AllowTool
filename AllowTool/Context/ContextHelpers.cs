using System.Collections.Generic;
using AllowTool.Core;
using AllowTool.Logic;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool.Context
{
  /// <summary>
  /// Injects enabled AllowTool reverse designators into RimWorld's
  /// <see cref="ReverseDesignatorDatabase"/> cleanly without reflection.
  /// </summary>
  public static class ReverseDesignatorInjector
  {
    /// <summary>
    /// Appends enabled AllowTool reverse designators to <paramref name="designators"/>.
    /// </summary>
    public static void InjectInto(List<Designator> designators)
    {
      if (designators == null)
      {
        return;
      }

      AllowToolSettingsData settings = AllowToolMod.SettingsData;
      IReadOnlyList<ReverseDesignatorDescriptor> entries = ToolRegistry.ReverseDesignators;
      for (int i = 0; i < entries.Count; i++)
      {
        ReverseDesignatorDescriptor entry = entries[i];
        if (!settings.IsReverseDesignatorEnabled(entry.Id))
        {
          continue;
        }

        Designator instance = entry.Factory();
        if (!ContainsDesignatorType(designators, instance.GetType()))
        {
          designators.Add(instance);
        }
      }
    }

    private static bool ContainsDesignatorType(
      List<Designator> designators,
      System.Type targetType)
    {
      for (int i = 0; i < designators.Count; i++)
      {
        if (designators[i].GetType() == targetType)
        {
          return true;
        }
      }
      return false;
    }
  }

  /// <summary>
  /// Renders the small mouse badge on designator buttons that have enabled
  /// right-click context actions.
  /// </summary>
  public static class DesignatorBadgeRenderer
  {
    private const float BadgeSize = 14f;
    private const float BadgeMargin = 4f;

    /// <summary>
    /// Draws the context menu mouse icon badge over <paramref name="designator"/>
    /// if enabled and applicable.
    /// </summary>
    public static void DrawBadgeIfApplicable(
      Designator designator,
      Vector2 topLeft,
      float width)
    {
      if (!AllowToolMod.SettingsData.ShowContextMenuBadge)
      {
        return;
      }
      if (!ContextActionRegistry.HasEnabledActions(designator))
      {
        return;
      }

      var badgeRect = new Rect(
        topLeft.x + width - BadgeSize - BadgeMargin,
        topLeft.y + BadgeMargin,
        BadgeSize,
        BadgeSize);
      GUI.DrawTexture(badgeRect, AllowToolTextures.RightClickOverlay);
    }
  }

  /// <summary>
  /// Processes global AllowTool hotkeys and the Context Action (=) hotkey
  /// during <see cref="UIRoot_Play.UIRootOnGUI"/>.
  /// </summary>
  public static class GlobalHotkeyHandler
  {
    /// <summary>
    /// Checks for active AllowTool key presses during OnGUI when safe to intercept.
    /// </summary>
    public static void HandleOnGUI()
    {
      if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null)
      {
        return;
      }
      Event? ev = Event.current;
      if (ev == null || ev.type != EventType.KeyDown)
      {
        return;
      }
      if (!string.IsNullOrEmpty(GUI.GetNameOfFocusedControl()) ||
          Find.WindowStack.WindowsPreventCameraMotion)
      {
        return;
      }

      if (AllowToolDefOf.AllowTool_ToolContextMenuAction != null &&
          AllowToolDefOf.AllowTool_ToolContextMenuAction.KeyDownEvent)
      {
        if (ContextActionExecutor.HandleContextHotkey())
        {
          ev.Use();
          return;
        }
      }

      if (!AllowToolMod.SettingsData.UseGlobalHotkeys)
      {
        return;
      }

      IReadOnlyList<ToolDescriptor> tools = ToolRegistry.Tools;
      for (int i = 0; i < tools.Count; i++)
      {
        ToolDescriptor tool = tools[i];
        if (!AllowToolMod.SettingsData.IsToolEnabled(tool.Id))
        {
          continue;
        }
        KeyBindingDef? binding = tool.HotkeyResolver();
        if (binding == null || !binding.KeyDownEvent)
        {
          continue;
        }

        Designator? ordersDesignator = FindToolInOrders(tool.DesignatorType) ?? tool.Factory();
        if (ordersDesignator is Designators.Designator_AllowAll allowAll)
        {
          allowAll.ProcessInput(ev);
        }
        else
        {
          Find.DesignatorManager.Select(ordersDesignator);
          ordersDesignator.Selected();
        }
        ev.Use();
        return;
      }
    }

    private static Designator? FindToolInOrders(System.Type type)
    {
      DesignationCategoryDef? orders = AllowToolDefOf.Orders;
      if (orders == null)
      {
        return null;
      }
      List<Designator> all = orders.AllResolvedDesignators;
      for (int i = 0; i < all.Count; i++)
      {
        if (all[i].GetType() == type)
        {
          return all[i];
        }
      }
      return null;
    }
  }
}
