using System;

namespace AllowTool.Logic
{
  /// <summary>
  /// Coordinates preservation of shared <c>KeyDown</c> events (such as Home for
  /// both game speed increase and Allow Everything) across RimWorld's
  /// <c>TimeControls.DoTimeControlsGUI</c>. Thread-safe and stateless.
  /// </summary>
  public static class TimeControlsHotkeyPreserver
  {
    /// <summary>
    /// Determines before <c>TimeControls.DoTimeControlsGUI</c> runs whether a
    /// consumed <c>KeyDown</c> event should be restored for AllowTool handling.
    /// </summary>
    /// <param name="isKeyDown">
    /// Whether the current GUI event is <c>KeyDown</c>.
    /// </param>
    /// <param name="hasActiveAllowToolHotkey">
    /// Callback evaluated only when <paramref name="isKeyDown"/> is <c>true</c>
    /// to check if an active AllowTool binding matches the current key.
    /// </param>
    /// <returns>
    /// <c>true</c> if the event should be restored when consumed.
    /// </returns>
    public static bool ShouldPreserveOnConsume(
      bool isKeyDown,
      Func<bool> hasActiveAllowToolHotkey)
    {
      if (hasActiveAllowToolHotkey == null)
      {
        throw new ArgumentNullException(nameof(hasActiveAllowToolHotkey));
      }

      return isKeyDown && hasActiveAllowToolHotkey();
    }

    /// <summary>
    /// Determines after <c>TimeControls.DoTimeControlsGUI</c> runs whether the
    /// event was consumed (<c>Used</c>) and must be restored to <c>KeyDown</c>.
    /// </summary>
    /// <param name="shouldPreserve">
    /// State returned by <see cref="ShouldPreserveOnConsume"/>.
    /// </param>
    /// <param name="isEventUsed">
    /// Whether the current GUI event type became <c>Used</c>.
    /// </param>
    /// <returns>
    /// <c>true</c> if the event should be restored to <c>KeyDown</c>.
    /// </returns>
    public static bool ShouldRestoreKeyDown(
      bool shouldPreserve,
      bool isEventUsed)
    {
      return shouldPreserve && isEventUsed;
    }
  }
}
