using AllowTool.Context;
using HarmonyLib;
using RimWorld;

namespace AllowTool.Patches
{
  /// <summary>
  /// Hooks <see cref="UIRoot_Play.UIRootOnGUI"/> to handle global AllowTool hotkeys
  /// and the Context Action (=) hotkey outside the Architect Orders tab.
  /// </summary>
  [HarmonyPatch(typeof(UIRoot_Play), nameof(UIRoot_Play.UIRootOnGUI))]
  public static class UIRootPatches
  {
    [HarmonyPostfix]
    public static void UIRootOnGUI_Postfix()
    {
      GlobalHotkeyHandler.HandleOnGUI();
    }
  }
}
