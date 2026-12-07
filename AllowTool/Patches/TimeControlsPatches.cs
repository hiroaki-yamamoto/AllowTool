using AllowTool.Context;
using AllowTool.Logic;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace AllowTool.Patches
{
  /// <summary>
  /// Hooks <see cref="TimeControls.DoTimeControlsGUI"/> so shared key bindings
  /// (such as Home for both speed up and Allow Everything) are not swallowed
  /// when RimWorld changes game speed before AllowTool handles hotkeys.
  /// </summary>
  [HarmonyPatch(typeof(TimeControls), nameof(TimeControls.DoTimeControlsGUI))]
  public static class TimeControlsPatches
  {
    [HarmonyPrefix]
    public static void DoTimeControlsGUI_Prefix(out bool __state)
    {
      Event? ev = Event.current;
      bool isKeyDown = ev != null && ev.type == EventType.KeyDown;
      __state = TimeControlsHotkeyPreserver.ShouldPreserveOnConsume(
        isKeyDown,
        GlobalHotkeyHandler.HasActiveHotkeyForCurrentKeyDown);
    }

    [HarmonyPostfix]
    public static void DoTimeControlsGUI_Postfix(bool __state)
    {
      Event? ev = Event.current;
      if (TimeControlsHotkeyPreserver.ShouldRestoreKeyDown(
        __state,
        ev != null && ev.type == EventType.Used))
      {
        ev!.type = EventType.KeyDown;
        ev.rawType = EventType.KeyDown;
      }
    }
  }
}
