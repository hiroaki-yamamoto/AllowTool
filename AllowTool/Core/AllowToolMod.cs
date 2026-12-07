using AllowTool.Context;
using AllowTool.Logic;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Native RimWorld <see cref="Mod"/> entry point managing settings persistence,
  /// Harmony patching, and the Mod Settings UI without HugsLib.
  /// </summary>
  public sealed class AllowToolMod : Mod
  {
    private static volatile AllowToolMod? _instance;

    private readonly AllowToolSettings _settings;
    private readonly AllowToolSettingsWindowRenderer _settingsRenderer =
      new AllowToolSettingsWindowRenderer();

    /// <summary>Gets the active <see cref="AllowToolMod"/> instance.</summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown if accessed before RimWorld constructs <see cref="AllowToolMod"/>.
    /// </exception>
    public static AllowToolMod Instance =>
      _instance ?? throw new InvalidOperationException("AllowToolMod is not initialized.");

    /// <summary>Gets the persistent <see cref="AllowToolSettings"/> instance.</summary>
    public static AllowToolSettings Settings => Instance._settings;

    /// <summary>Gets the underlying <see cref="AllowToolSettingsData"/>.</summary>
    public static AllowToolSettingsData SettingsData => Instance._settings.Data;

    /// <summary>
    /// Initializes the mod, loads settings, registers context providers, and
    /// applies Harmony patches.
    /// </summary>
    /// <param name="content">RimWorld mod content pack.</param>
    public AllowToolMod(ModContentPack content) : base(content)
    {
      _instance = this;
      _settings = GetSettings<AllowToolSettings>();
      _settings.Data.ClampAll();

      ContextActionProviders.RegisterAll();

      var harmony = new Harmony("AllowTool.CleanRoom");
      harmony.PatchAll(typeof(AllowToolMod).Assembly);
    }

    /// <summary>
    /// Writes settings to disk and refreshes live runtime state such as WorkType
    /// visibility and reverse designators.
    /// </summary>
    public static void WriteCurrentSettings()
    {
      AllowToolMod? instance = _instance;
      if (instance == null)
      {
        return;
      }
      instance.WriteSettings();
    }

    /// <summary>
    /// Applies settings changes immediately to WorkTypes and reverse designators.
    /// </summary>
    public static void ApplyLiveSettings()
    {
      WorkTypeVisibilityManager.ApplySettings();
      if (Current.ProgramState == ProgramState.Playing)
      {
        Find.ReverseDesignatorDatabase?.Reinit();
      }
    }

    /// <inheritdoc />
    public override string SettingsCategory()
    {
      return "AllowTool_SettingsCategory".Translate();
    }

    /// <inheritdoc />
    public override void WriteSettings()
    {
      _settings.Data.ClampAll();
      base.WriteSettings();
      ApplyLiveSettings();
    }

    /// <inheritdoc />
    public override void DoSettingsWindowContents(Rect inRect)
    {
      _settingsRenderer.Draw(inRect, _settings.Data);
    }
  }
}
