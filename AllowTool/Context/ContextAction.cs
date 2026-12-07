using System;
using System.Collections.Generic;
using AllowTool.Core;
using AllowTool.Logic;
using Verse;

namespace AllowTool.Context
{
  /// <summary>
  /// Describes an executable right-click / hotkey context action attached to a
  /// RimWorld <see cref="Designator"/>.
  /// </summary>
  public sealed class ContextAction
  {
    /// <summary>Gets the localization key for the menu option label.</summary>
    public string LabelKey { get; }

    /// <summary>Gets the optional sound played on execution.</summary>
    public SoundDef? Sound { get; }

    /// <summary>Gets the predicate determining if the action should appear/apply.</summary>
    public Func<Map, Designator, bool> IsApplicable { get; }

    /// <summary>Gets the execution delegate returning the number of affected targets.</summary>
    public Func<Map, Designator, int> Execute { get; }

    /// <summary>Gets an optional feedback message key taking the affected count.</summary>
    public string? FeedbackKey { get; }

    /// <summary>
    /// Initializes a new <see cref="ContextAction"/>.
    /// </summary>
    public ContextAction(
      string labelKey,
      SoundDef? sound,
      Func<Map, Designator, bool> isApplicable,
      Func<Map, Designator, int> execute,
      string? feedbackKey = null)
    {
      LabelKey = labelKey;
      Sound = sound;
      IsApplicable = isApplicable;
      Execute = execute;
      FeedbackKey = feedbackKey;
    }
  }

  /// <summary>
  /// Thread-safe singleton registry mapping <see cref="Designator"/> CLR types to
  /// their registered <see cref="ContextAction"/> descriptors.
  /// </summary>
  public static class ContextActionRegistry
  {
    private static readonly TypedActionRegistry<ContextAction> _registry =
      new TypedActionRegistry<ContextAction>();

    /// <summary>
    /// Registers one or more context actions for <typeparamref name="TDesignator"/>.
    /// </summary>
    public static void Register<TDesignator>(params ContextAction[] actions)
      where TDesignator : Designator
    {
      _registry.Register(typeof(TDesignator), actions);
    }

    /// <summary>
    /// Returns all registered context actions for <paramref name="designator"/>,
    /// or an empty list if its provider is disabled or unregistered.
    /// </summary>
    public static IReadOnlyList<ContextAction> GetEnabledActions(Designator? designator)
    {
      if (designator == null)
      {
        return Array.Empty<ContextAction>();
      }

      Type type = designator.GetType();
      if (ToolRegistry.TryGetProviderId(type, out string providerId) &&
          !AllowToolMod.SettingsData.IsContextProviderEnabled(providerId))
      {
        return Array.Empty<ContextAction>();
      }

      return _registry.GetActions(type);
    }

    /// <summary>
    /// Checks whether <paramref name="designator"/> currently has any enabled context actions.
    /// </summary>
    public static bool HasEnabledActions(Designator? designator)
    {
      return GetEnabledActions(designator).Count > 0;
    }
  }
}
