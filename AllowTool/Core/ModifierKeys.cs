using UnityEngine;

namespace AllowTool.Core
{
  /// <summary>
  /// Centralized modifier-key queries shared across designators, context
  /// actions, and Harmony UI patches. Thread-safe and stateless.
  /// </summary>
  public static class ModifierKeys
  {
    /// <summary>
    /// Returns <c>true</c> if either Shift key is currently held.
    /// </summary>
    public static bool IsShiftHeld()
    {
      return Event.current?.shift == true ||
        Input.GetKey(KeyCode.LeftShift) ||
        Input.GetKey(KeyCode.RightShift);
    }

    /// <summary>
    /// Returns <c>true</c> if Control (or Command on macOS) is currently held.
    /// </summary>
    public static bool IsControlHeld()
    {
      return Event.current?.control == true ||
        Event.current?.command == true ||
        Input.GetKey(KeyCode.LeftControl) ||
        Input.GetKey(KeyCode.RightControl) ||
        Input.GetKey(KeyCode.LeftCommand) ||
        Input.GetKey(KeyCode.RightCommand);
    }

    /// <summary>
    /// Returns <c>true</c> if either Alt key is currently held.
    /// </summary>
    public static bool IsAltHeld()
    {
      return Event.current?.alt == true ||
        Input.GetKey(KeyCode.LeftAlt) ||
        Input.GetKey(KeyCode.RightAlt);
    }
  }
}
