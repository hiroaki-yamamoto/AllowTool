using System;
using System.Collections.Generic;
using AllowTool.Context;
using AllowTool.Logic;
using HarmonyLib;
using RimWorld;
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
    private static AllowToolMod? _instance;

    private Vector2 _scrollPosition = Vector2.zero;
    private bool _expandTools = true;
    private bool _expandContextProviders;
    private bool _expandReverseDesignators;

    private string? _selectionLimitBuf;
    private string? _finishOffMeleeBuf;
    private string? _stripMineHorizBuf;
    private string? _stripMineVertBuf;
    private string? _maxConnectedMineBuf;

    /// <summary>Gets the active <see cref="AllowToolMod"/> instance.</summary>
    public static AllowToolMod Instance =>
      _instance ?? throw new InvalidOperationException("AllowToolMod is not initialized.");

    /// <summary>Gets the persistent <see cref="AllowToolSettings"/> instance.</summary>
    public static AllowToolSettings Settings => Instance._settings;

    /// <summary>Gets the underlying <see cref="AllowToolSettingsData"/>.</summary>
    public static AllowToolSettingsData SettingsData => Instance._settings.Data;

    private readonly AllowToolSettings _settings;

    /// <summary>
    /// Initializes the mod, loads settings, and applies Harmony patches.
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
      if (_instance == null)
      {
        return;
      }
      _instance._settings.Data.ClampAll();
      _instance.WriteSettings();
      ApplyLiveSettings();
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
      AllowToolSettingsData data = _settings.Data;
      float viewHeight = CalculateSettingsContentHeight();
      var viewRect = new Rect(0f, 0f, inRect.width - 20f, viewHeight);

      Widgets.BeginScrollView(inRect, ref _scrollPosition, viewRect);
      var listing = new Listing_Standard();
      listing.Begin(viewRect);

      // General & UI
      listing.Label("AllowTool_Settings_SectionGeneral".Translate());
      listing.GapLine(6f);

      bool useGlobalHotkeys = data.UseGlobalHotkeys;
      listing.CheckboxLabeled(
        "AllowTool_Setting_UseGlobalHotkeys".Translate(),
        ref useGlobalHotkeys,
        "AllowTool_Setting_UseGlobalHotkeys_Desc".Translate());
      data.UseGlobalHotkeys = useGlobalHotkeys;

      bool showBadge = data.ShowContextMenuBadge;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ShowContextMenuBadge".Translate(),
        ref showBadge,
        "AllowTool_Setting_ShowContextMenuBadge_Desc".Translate());
      data.ShowContextMenuBadge = showBadge;

      bool showWatermark = data.ShowContextMenuWatermark;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ShowContextMenuWatermark".Translate(),
        ref showWatermark,
        "AllowTool_Setting_ShowContextMenuWatermark_Desc".Translate());
      data.ShowContextMenuWatermark = showWatermark;

      bool extendedContextHotkey = data.ExtendedContextHotkey;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ExtendedContextHotkey".Translate(),
        ref extendedContextHotkey,
        "AllowTool_Setting_ExtendedContextHotkey_Desc".Translate());
      data.ExtendedContextHotkey = extendedContextHotkey;

      bool shiftPickup = data.EnableShiftClickToolPickup;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ShiftClickToolPickup".Translate(),
        ref shiftPickup,
        "AllowTool_Setting_ShiftClickToolPickup_Desc".Translate());
      data.EnableShiftClickToolPickup = shiftPickup;

      bool replaceIcons = data.ReplaceForbidAllowIcons;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ReplaceForbidAllowIcons".Translate(),
        ref replaceIcons,
        "AllowTool_Setting_ReplaceForbidAllowIcons_Desc".Translate());
      data.ReplaceForbidAllowIcons = replaceIcons;

      int selLimit = data.SelectionLimit;
      listing.TextFieldNumericLabeled(
        "AllowTool_Setting_SelectionLimit".Translate(),
        ref selLimit,
        ref _selectionLimitBuf,
        AllowToolSettingsData.MinSelectionLimit,
        AllowToolSettingsData.MaxSelectionLimit);
      data.SelectionLimit = selLimit;

      int maxMine = data.MaxConnectedMineCellsLimit;
      listing.TextFieldNumericLabeled(
        "AllowTool_Setting_MaxConnectedMineCells".Translate(),
        ref maxMine,
        ref _maxConnectedMineBuf,
        AllowToolSettingsData.MinConnectedMineCells,
        AllowToolSettingsData.MaxConnectedMineCells);
      data.MaxConnectedMineCellsLimit = maxMine;

      listing.Gap(10f);

      // Haul+ & Finish Off
      listing.Label("AllowTool_Settings_SectionWork".Translate());
      listing.GapLine(6f);

      bool showHaulPlus = data.ShowHaulPlusWorkType;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ShowHaulPlus".Translate(),
        ref showHaulPlus,
        "AllowTool_Setting_ShowHaulPlus_Desc".Translate());
      data.ShowHaulPlusWorkType = showHaulPlus;

      bool storageAlert = data.StorageSpaceAlert;
      listing.CheckboxLabeled(
        "AllowTool_Setting_StorageSpaceAlert".Translate(),
        ref storageAlert,
        "AllowTool_Setting_StorageSpaceAlert_Desc".Translate());
      data.StorageSpaceAlert = storageAlert;

      bool showFinishOff = data.ShowFinishOffWorkType;
      listing.CheckboxLabeled(
        "AllowTool_Setting_ShowFinishOff".Translate(),
        ref showFinishOff,
        "AllowTool_Setting_ShowFinishOff_Desc".Translate());
      data.ShowFinishOffWorkType = showFinishOff;

      int minMelee = data.FinishOffMinMeleeSkill;
      listing.TextFieldNumericLabeled(
        "AllowTool_Setting_FinishOffMinMelee".Translate(),
        ref minMelee,
        ref _finishOffMeleeBuf,
        AllowToolSettingsData.MinFinishOffMeleeSkill,
        AllowToolSettingsData.MaxFinishOffMeleeSkill);
      data.FinishOffMinMeleeSkill = minMelee;

      bool finishUnforbids = data.FinishOffUnforbidsDrops;
      listing.CheckboxLabeled(
        "AllowTool_Setting_FinishOffUnforbids".Translate(),
        ref finishUnforbids,
        "AllowTool_Setting_FinishOffUnforbids_Desc".Translate());
      data.FinishOffUnforbidsDrops = finishUnforbids;

      listing.Gap(10f);

      // Drafted Hunt
      listing.Label("AllowTool_Settings_SectionDraftedHunt".Translate());
      listing.GapLine(6f);

      bool enableDraftedHunt = data.EnableDraftedHunt;
      listing.CheckboxLabeled(
        "AllowTool_Setting_EnableDraftedHunt".Translate(),
        ref enableDraftedHunt);
      data.EnableDraftedHunt = enableDraftedHunt;

      bool finishDowned = data.DraftedHuntFinishDowned;
      listing.CheckboxLabeled(
        "AllowTool_Setting_DraftedHuntFinishDowned".Translate(),
        ref finishDowned);
      data.DraftedHuntFinishDowned = finishDowned;

      bool designatedOnly = data.DraftedHuntDesignatedOnly;
      listing.CheckboxLabeled(
        "AllowTool_Setting_DraftedHuntDesignatedOnly".Translate(),
        ref designatedOnly);
      data.DraftedHuntDesignatedOnly = designatedOnly;

      bool unforbidPrey = data.DraftedHuntUnforbidPrey;
      listing.CheckboxLabeled(
        "AllowTool_Setting_DraftedHuntUnforbidPrey".Translate(),
        ref unforbidPrey);
      data.DraftedHuntUnforbidPrey = unforbidPrey;

      listing.Gap(10f);

      // Strip Mine
      listing.Label("AllowTool_Settings_SectionStripMine".Translate());
      listing.GapLine(6f);

      int stripX = data.StripMineHorizontalSpacing;
      listing.TextFieldNumericLabeled(
        "AllowTool_Setting_StripMineHoriz".Translate(),
        ref stripX,
        ref _stripMineHorizBuf,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing);
      data.StripMineHorizontalSpacing = stripX;

      int stripZ = data.StripMineVerticalSpacing;
      listing.TextFieldNumericLabeled(
        "AllowTool_Setting_StripMineVert".Translate(),
        ref stripZ,
        ref _stripMineVertBuf,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing);
      data.StripMineVerticalSpacing = stripZ;

      bool showStripWin = data.StripMineShowWindow;
      listing.CheckboxLabeled(
        "AllowTool_Setting_StripMineShowWindow".Translate(),
        ref showStripWin);
      data.StripMineShowWindow = showStripWin;

      bool varOffset = data.StripMineVariableOffset;
      listing.CheckboxLabeled(
        "AllowTool_Setting_StripMineVariableOffset".Translate(),
        ref varOffset);
      data.StripMineVariableOffset = varOffset;

      listing.Gap(12f);

      // Collapsible: Enabled Tools
      if (listing.ButtonText(FormatSectionHeader(
        "AllowTool_Settings_SectionTools".Translate(), _expandTools)))
      {
        _expandTools = !_expandTools;
      }
      if (_expandTools)
      {
        IReadOnlyList<ToolDescriptor> tools = ToolRegistry.Tools;
        for (int i = 0; i < tools.Count; i++)
        {
          ToolDescriptor tool = tools[i];
          bool enabled = data.IsToolEnabled(tool.Id);
          listing.CheckboxLabeled(tool.LabelKey.Translate(), ref enabled);
          data.SetToolEnabled(tool.Id, enabled);
        }
      }

      listing.Gap(6f);

      // Collapsible: Context Providers
      if (listing.ButtonText(FormatSectionHeader(
        "AllowTool_Settings_SectionProviders".Translate(), _expandContextProviders)))
      {
        _expandContextProviders = !_expandContextProviders;
      }
      if (_expandContextProviders)
      {
        IReadOnlyList<ContextProviderDescriptor> providers = ToolRegistry.ContextProviders;
        for (int i = 0; i < providers.Count; i++)
        {
          ContextProviderDescriptor p = providers[i];
          bool enabled = data.IsContextProviderEnabled(p.Id);
          listing.CheckboxLabeled(p.LabelKey.Translate(), ref enabled);
          data.SetContextProviderEnabled(p.Id, enabled);
        }
      }

      listing.Gap(6f);

      // Collapsible: Reverse Designators
      if (listing.ButtonText(FormatSectionHeader(
        "AllowTool_Settings_SectionReverse".Translate(), _expandReverseDesignators)))
      {
        _expandReverseDesignators = !_expandReverseDesignators;
      }
      if (_expandReverseDesignators)
      {
        IReadOnlyList<ReverseDesignatorDescriptor> reverse = ToolRegistry.ReverseDesignators;
        for (int i = 0; i < reverse.Count; i++)
        {
          ReverseDesignatorDescriptor r = reverse[i];
          bool enabled = data.IsReverseDesignatorEnabled(r.Id);
          listing.CheckboxLabeled(r.LabelKey.Translate(), ref enabled);
          data.SetReverseDesignatorEnabled(r.Id, enabled);
        }
      }

      listing.Gap(12f);
      if (listing.ButtonText("AllowTool_Settings_ResetDefaults".Translate()))
      {
        data.ResetToDefaults();
        _selectionLimitBuf = null;
        _finishOffMeleeBuf = null;
        _stripMineHorizBuf = null;
        _stripMineVertBuf = null;
        _maxConnectedMineBuf = null;
      }

      listing.End();
      Widgets.EndScrollView();
    }

    private float CalculateSettingsContentHeight()
    {
      float baseHeight = 760f;
      if (_expandTools)
      {
        baseHeight += ToolRegistry.Tools.Count * 28f + 16f;
      }
      if (_expandContextProviders)
      {
        baseHeight += ToolRegistry.ContextProviders.Count * 28f + 16f;
      }
      if (_expandReverseDesignators)
      {
        baseHeight += ToolRegistry.ReverseDesignators.Count * 28f + 16f;
      }
      return baseHeight;
    }

    private static string FormatSectionHeader(string label, bool expanded)
    {
      return expanded ? $"[-] {label}" : $"[+] {label}";
    }
  }
}
