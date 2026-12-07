using System.Collections.Generic;
using AllowTool.Core;
using AllowTool.Designators;
using RimWorld;
using Verse;
using Verse.Sound;

namespace AllowTool.Context
{
  /// <summary>
  /// Builds right-click <see cref="FloatMenuOption"/> lists and executes context
  /// actions via the Context Action hotkey (=), including extended selection mode.
  /// </summary>
  public static class ContextActionExecutor
  {
    /// <summary>
    /// Generates <see cref="FloatMenuOption"/> entries for <paramref name="designator"/>
    /// on the current map.
    /// </summary>
    public static IEnumerable<FloatMenuOption> BuildFloatMenuOptions(Designator designator)
    {
      Map? map = Find.CurrentMap;
      if (map == null)
      {
        yield break;
      }

      IReadOnlyList<ContextAction> actions = ContextActionRegistry.GetEnabledActions(designator);
      for (int i = 0; i < actions.Count; i++)
      {
        ContextAction action = actions[i];
        bool applicable = action.IsApplicable(map, designator);
        yield return new FloatMenuOption(
          action.LabelKey.Translate(),
          applicable ? () => ExecuteAction(action, map, designator) : null,
          MenuOptionPriority.Default);
      }
    }

    /// <summary>
    /// Executes the primary context action for the currently selected designator,
    /// or when <see cref="AllowToolSettingsData.ExtendedContextHotkey"/> is enabled
    /// and objects are selected, infers the best applicable Orders action.
    /// </summary>
    public static bool HandleContextHotkey()
    {
      Map? map = Find.CurrentMap;
      if (map == null)
      {
        return false;
      }

      Designator? selectedDesignator = Find.DesignatorManager.SelectedDesignator;
      if (selectedDesignator != null)
      {
        return TryExecutePrimaryFor(selectedDesignator, map);
      }

      if (!AllowToolMod.SettingsData.ExtendedContextHotkey ||
          Find.Selector.NumSelected == 0)
      {
        return false;
      }

      // Extended mode priority: Mine connected ores -> Cancel of type -> Select similar.
      var mine = ToolRegistry.FindOrdersDesignator<Designator_Mine>();
      if (mine != null &&
          AllowToolMod.SettingsData.IsContextProviderEnabled("Context_Mine") &&
          ContextActionProviders.HasConnectedMineSeeds(map))
      {
        return TryExecutePrimaryFor(mine, map);
      }

      var cancel = ToolRegistry.FindOrdersDesignator<Designator_Cancel>();
      if (cancel != null &&
          AllowToolMod.SettingsData.IsContextProviderEnabled("Context_Cancel") &&
          ContextActionProviders.HasCancelableSelection(map))
      {
        return TryExecutePrimaryFor(cancel, map);
      }

      var selectSimilar = ToolRegistry.FindOrdersDesignator<Designator_SelectSimilar>();
      if (selectSimilar != null &&
          selectSimilar.Visible &&
          AllowToolMod.SettingsData.IsContextProviderEnabled("Context_SelectSimilar"))
      {
        return TryExecutePrimaryFor(selectSimilar, map);
      }

      return false;
    }

    private static bool TryExecutePrimaryFor(Designator designator, Map map)
    {
      IReadOnlyList<ContextAction> actions = ContextActionRegistry.GetEnabledActions(designator);
      for (int i = 0; i < actions.Count; i++)
      {
        ContextAction action = actions[i];
        if (action.IsApplicable(map, designator))
        {
          ExecuteAction(action, map, designator);
          return true;
        }
      }
      return false;
    }

    private static void ExecuteAction(ContextAction action, Map map, Designator designator)
    {
      int count = action.Execute(map, designator);
      if (count > 0)
      {
        action.Sound?.PlayOneShotOnCamera(map);
        if (!string.IsNullOrEmpty(action.FeedbackKey))
        {
          Messages.Message(
            action.FeedbackKey!.Translate(count),
            MessageTypeDefOf.SilentInput,
            historical: false);
        }
      }
      else
      {
        SoundDefOf.Designate_Failed.PlayOneShotOnCamera(map);
        Messages.Message(
          "AllowTool_Context_NoTargets".Translate(),
          MessageTypeDefOf.RejectInput,
          historical: false);
      }
    }
  }
}
