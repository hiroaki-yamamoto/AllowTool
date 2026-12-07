using AllowTool.Logic;
using UnityEngine;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// Renders the AllowTool Mod Settings window contents, keeping UI state and
  /// layout separate from <see cref="AllowToolMod"/> lifecycle management.
  /// </summary>
  internal sealed class AllowToolSettingsWindowRenderer
  {
    private const float BaseContentHeight = 760f;
    private const float RowHeightEstimate = 28f;
    private const float SectionPadding = 16f;
    private const float ScrollbarReserveWidth = 20f;

    private Vector2 _scrollPosition = Vector2.zero;
    private bool _expandTools = true;
    private bool _expandContextProviders;
    private bool _expandReverseDesignators;

    private string? _selectionLimitBuf;
    private string? _finishOffMeleeBuf;
    private string? _stripMineHorizBuf;
    private string? _stripMineVertBuf;
    private string? _maxConnectedMineBuf;

    /// <summary>
    /// Draws the scrollable settings UI for <paramref name="data"/> inside
    /// <paramref name="inRect"/>.
    /// </summary>
    /// <param name="inRect">Available settings window rectangle.</param>
    /// <param name="data">Mutable settings data model.</param>
    public void Draw(Rect inRect, AllowToolSettingsData data)
    {
      float viewHeight = CalculateContentHeight();
      var viewRect = new Rect(0f, 0f, inRect.width - ScrollbarReserveWidth, viewHeight);

      Widgets.BeginScrollView(inRect, ref _scrollPosition, viewRect);
      var listing = new Listing_Standard();
      listing.Begin(viewRect);

      DrawGeneralSection(listing, data);
      listing.Gap(10f);
      DrawWorkSection(listing, data);
      listing.Gap(10f);
      DrawDraftedHuntSection(listing, data);
      listing.Gap(10f);
      DrawStripMineSection(listing, data);
      listing.Gap(12f);
      DrawCollapsibleToggleSections(listing, data);
      listing.Gap(12f);

      if (listing.ButtonText("AllowTool_Settings_ResetDefaults".Translate()))
      {
        data.ResetToDefaults();
        ClearNumericBuffers();
      }

      listing.End();
      Widgets.EndScrollView();
    }

    private void DrawGeneralSection(Listing_Standard listing, AllowToolSettingsData data)
    {
      DrawSectionHeader(listing, "AllowTool_Settings_SectionGeneral");

      DrawCheckbox(
        listing,
        "AllowTool_Setting_UseGlobalHotkeys",
        "AllowTool_Setting_UseGlobalHotkeys_Desc",
        data.UseGlobalHotkeys,
        v => data.UseGlobalHotkeys = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ShowContextMenuBadge",
        "AllowTool_Setting_ShowContextMenuBadge_Desc",
        data.ShowContextMenuBadge,
        v => data.ShowContextMenuBadge = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ShowContextMenuWatermark",
        "AllowTool_Setting_ShowContextMenuWatermark_Desc",
        data.ShowContextMenuWatermark,
        v => data.ShowContextMenuWatermark = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ExtendedContextHotkey",
        "AllowTool_Setting_ExtendedContextHotkey_Desc",
        data.ExtendedContextHotkey,
        v => data.ExtendedContextHotkey = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ShiftClickToolPickup",
        "AllowTool_Setting_ShiftClickToolPickup_Desc",
        data.EnableShiftClickToolPickup,
        v => data.EnableShiftClickToolPickup = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ReplaceForbidAllowIcons",
        "AllowTool_Setting_ReplaceForbidAllowIcons_Desc",
        data.ReplaceForbidAllowIcons,
        v => data.ReplaceForbidAllowIcons = v);

      DrawIntField(
        listing,
        "AllowTool_Setting_SelectionLimit",
        data.SelectionLimit,
        v => data.SelectionLimit = v,
        ref _selectionLimitBuf,
        AllowToolSettingsData.MinSelectionLimit,
        AllowToolSettingsData.MaxSelectionLimit);
      DrawIntField(
        listing,
        "AllowTool_Setting_MaxConnectedMineCells",
        data.MaxConnectedMineCellsLimit,
        v => data.MaxConnectedMineCellsLimit = v,
        ref _maxConnectedMineBuf,
        AllowToolSettingsData.MinConnectedMineCells,
        AllowToolSettingsData.MaxConnectedMineCells);
    }

    private void DrawWorkSection(Listing_Standard listing, AllowToolSettingsData data)
    {
      DrawSectionHeader(listing, "AllowTool_Settings_SectionWork");

      DrawCheckbox(
        listing,
        "AllowTool_Setting_ShowHaulPlus",
        "AllowTool_Setting_ShowHaulPlus_Desc",
        data.ShowHaulPlusWorkType,
        v => data.ShowHaulPlusWorkType = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_StorageSpaceAlert",
        "AllowTool_Setting_StorageSpaceAlert_Desc",
        data.StorageSpaceAlert,
        v => data.StorageSpaceAlert = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_ShowFinishOff",
        "AllowTool_Setting_ShowFinishOff_Desc",
        data.ShowFinishOffWorkType,
        v => data.ShowFinishOffWorkType = v);
      DrawIntField(
        listing,
        "AllowTool_Setting_FinishOffMinMelee",
        data.FinishOffMinMeleeSkill,
        v => data.FinishOffMinMeleeSkill = v,
        ref _finishOffMeleeBuf,
        AllowToolSettingsData.MinFinishOffMeleeSkill,
        AllowToolSettingsData.MaxFinishOffMeleeSkill);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_FinishOffUnforbids",
        "AllowTool_Setting_FinishOffUnforbids_Desc",
        data.FinishOffUnforbidsDrops,
        v => data.FinishOffUnforbidsDrops = v);
    }

    private static void DrawDraftedHuntSection(
      Listing_Standard listing,
      AllowToolSettingsData data)
    {
      DrawSectionHeader(listing, "AllowTool_Settings_SectionDraftedHunt");

      DrawCheckbox(
        listing,
        "AllowTool_Setting_EnableDraftedHunt",
        null,
        data.EnableDraftedHunt,
        v => data.EnableDraftedHunt = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_DraftedHuntFinishDowned",
        null,
        data.DraftedHuntFinishDowned,
        v => data.DraftedHuntFinishDowned = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_DraftedHuntDesignatedOnly",
        null,
        data.DraftedHuntDesignatedOnly,
        v => data.DraftedHuntDesignatedOnly = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_DraftedHuntUnforbidPrey",
        null,
        data.DraftedHuntUnforbidPrey,
        v => data.DraftedHuntUnforbidPrey = v);
    }

    private void DrawStripMineSection(Listing_Standard listing, AllowToolSettingsData data)
    {
      DrawSectionHeader(listing, "AllowTool_Settings_SectionStripMine");

      DrawIntField(
        listing,
        "AllowTool_Setting_StripMineHoriz",
        data.StripMineHorizontalSpacing,
        v => data.StripMineHorizontalSpacing = v,
        ref _stripMineHorizBuf,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing);
      DrawIntField(
        listing,
        "AllowTool_Setting_StripMineVert",
        data.StripMineVerticalSpacing,
        v => data.StripMineVerticalSpacing = v,
        ref _stripMineVertBuf,
        AllowToolSettingsData.MinStripMineSpacing,
        AllowToolSettingsData.MaxStripMineSpacing);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_StripMineShowWindow",
        null,
        data.StripMineShowWindow,
        v => data.StripMineShowWindow = v);
      DrawCheckbox(
        listing,
        "AllowTool_Setting_StripMineVariableOffset",
        null,
        data.StripMineVariableOffset,
        v => data.StripMineVariableOffset = v);
    }

    private void DrawCollapsibleToggleSections(
      Listing_Standard listing,
      AllowToolSettingsData data)
    {
      DrawCollapsibleToggleList(
        listing,
        "AllowTool_Settings_SectionTools",
        ref _expandTools,
        ToolRegistry.Tools,
        static t => t.Id,
        static t => t.LabelKey,
        data.IsToolEnabled,
        data.SetToolEnabled);

      listing.Gap(6f);

      DrawCollapsibleToggleList(
        listing,
        "AllowTool_Settings_SectionProviders",
        ref _expandContextProviders,
        ToolRegistry.ContextProviders,
        static p => p.Id,
        static p => p.LabelKey,
        data.IsContextProviderEnabled,
        data.SetContextProviderEnabled);

      listing.Gap(6f);

      DrawCollapsibleToggleList(
        listing,
        "AllowTool_Settings_SectionReverse",
        ref _expandReverseDesignators,
        ToolRegistry.ReverseDesignators,
        static r => r.Id,
        static r => r.LabelKey,
        data.IsReverseDesignatorEnabled,
        data.SetReverseDesignatorEnabled);
    }

    private static void DrawCollapsibleToggleList<T>(
      Listing_Standard listing,
      string sectionKey,
      ref bool expanded,
      IReadOnlyList<T> items,
      Func<T, string> getId,
      Func<T, string> getLabelKey,
      Func<string, bool> isEnabled,
      Action<string, bool> setEnabled)
    {
      if (listing.ButtonText(FormatSectionHeader(sectionKey.Translate(), expanded)))
      {
        expanded = !expanded;
      }

      if (!expanded)
      {
        return;
      }

      for (int i = 0; i < items.Count; i++)
      {
        string id = getId(items[i]);
        bool enabled = isEnabled(id);
        listing.CheckboxLabeled(getLabelKey(items[i]).Translate(), ref enabled);
        setEnabled(id, enabled);
      }
    }

    private static void DrawSectionHeader(Listing_Standard listing, string labelKey)
    {
      listing.Label(labelKey.Translate());
      listing.GapLine(6f);
    }

    private static void DrawCheckbox(
      Listing_Standard listing,
      string labelKey,
      string? tooltipKey,
      bool currentValue,
      Action<bool> setter)
    {
      bool value = currentValue;
      if (tooltipKey != null)
      {
        listing.CheckboxLabeled(labelKey.Translate(), ref value, tooltipKey.Translate());
      }
      else
      {
        listing.CheckboxLabeled(labelKey.Translate(), ref value);
      }
      setter(value);
    }

    private static void DrawIntField(
      Listing_Standard listing,
      string labelKey,
      int currentValue,
      Action<int> setter,
      ref string? buffer,
      int min,
      int max)
    {
      int value = currentValue;
      listing.TextFieldNumericLabeled(labelKey.Translate(), ref value, ref buffer, min, max);
      setter(value);
    }

    private void ClearNumericBuffers()
    {
      _selectionLimitBuf = null;
      _finishOffMeleeBuf = null;
      _stripMineHorizBuf = null;
      _stripMineVertBuf = null;
      _maxConnectedMineBuf = null;
    }

    private float CalculateContentHeight()
    {
      float height = BaseContentHeight;
      if (_expandTools)
      {
        height += ToolRegistry.Tools.Count * RowHeightEstimate + SectionPadding;
      }
      if (_expandContextProviders)
      {
        height += ToolRegistry.ContextProviders.Count * RowHeightEstimate + SectionPadding;
      }
      if (_expandReverseDesignators)
      {
        height += ToolRegistry.ReverseDesignators.Count * RowHeightEstimate + SectionPadding;
      }
      return height;
    }

    private static string FormatSectionHeader(string label, bool expanded)
    {
      return expanded ? $"[-] {label}" : $"[+] {label}";
    }
  }
}
