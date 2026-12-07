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
    /// Returns <c>true</c> when the current <c>KeyDown</c> event matches an
    /// active AllowTool context or designator hotkey that is eligible to run.
    /// </summary>
    public static bool HasActiveHotkeyForCurrentKeyDown()
    {
      if (!CanInterceptKeyDown(out _))
      {
        return false;
      }

      if (IsContextHotkeyPressed())
      {
        return true;
      }

      if (!AllowToolMod.SettingsData.UseGlobalHotkeys && !IsOrdersPanelOpen())
      {
        return false;
      }

      return FindMatchingEnabledTool() != null;
    }

    /// <summary>
    /// Checks for active AllowTool key presses during OnGUI when safe to intercept.
    /// </summary>
    public static void HandleOnGUI()
    {
      if (!CanInterceptKeyDown(out Event? ev) || ev == null)
      {
        return;
      }

      if (IsContextHotkeyPressed() && ContextActionExecutor.HandleContextHotkey())
      {
        ev.Use();
        return;
      }

      if (!AllowToolMod.SettingsData.UseGlobalHotkeys)
      {
        return;
      }

      ToolDescriptor? tool = FindMatchingEnabledTool();
      if (tool == null)
      {
        return;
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
    }

    private static bool CanInterceptKeyDown(out Event? ev)
    {
      ev = null;
      if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null)
      {
        return false;
      }

      Event? current = Event.current;
      if (current == null || current.type != EventType.KeyDown)
      {
        return false;
      }

      if (!string.IsNullOrEmpty(GUI.GetNameOfFocusedControl()) ||
          Find.WindowStack.WindowsPreventCameraMotion)
      {
        return false;
      }

      ev = current;
      return true;
    }

    private static bool IsContextHotkeyPressed()
    {
      return AllowToolDefOf.AllowTool_ToolContextMenuAction != null &&
        AllowToolDefOf.AllowTool_ToolContextMenuAction.KeyDownEvent;
    }

    private static bool IsOrdersPanelOpen()
    {
      if (Find.MainTabsRoot?.OpenTab != MainButtonDefOf.Architect)
      {
        return false;
      }

      var arch = Find.MainTabsRoot.OpenTab.TabWindow as MainTabWindow_Architect;
      return arch?.selectedDesPanel?.def == AllowToolDefOf.Orders;
    }

    private static ToolDescriptor? FindMatchingEnabledTool()
    {
      IReadOnlyList<ToolDescriptor> tools = ToolRegistry.Tools;
      for (int i = 0; i < tools.Count; i++)
      {
        ToolDescriptor tool = tools[i];
        if (!AllowToolMod.SettingsData.IsToolEnabled(tool.Id))
        {
          continue;
        }
        KeyBindingDef? binding = tool.HotkeyResolver();
        if (binding != null && binding.KeyDownEvent)
        {
          return tool;
        }
      }
      return null;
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
