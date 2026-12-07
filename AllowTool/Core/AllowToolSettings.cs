using System.Collections.Generic;
using AllowTool.Logic;
using Verse;

namespace AllowTool.Core
{
  /// <summary>
  /// RimWorld <see cref="ModSettings"/> wrapper persisting <see cref="AllowToolSettingsData"/>
  /// via Scribe XML serialization.
  /// </summary>
  public sealed class AllowToolSettings : ModSettings
  {
    private List<string> _disabledToolsBuffer = new List<string>();
    private List<string> _disabledProvidersBuffer = new List<string>();
    private List<string> _disabledReverseBuffer = new List<string>();

    /// <summary>Gets the underlying configuration data model.</summary>
    public AllowToolSettingsData Data { get; } = new AllowToolSettingsData();

    /// <inheritdoc />
    public override void ExposeData()
    {
      base.ExposeData();

      if (Scribe.mode == LoadSaveMode.Saving)
      {
        _disabledToolsBuffer = new List<string>(Data.DisabledTools);
        _disabledProvidersBuffer = new List<string>(Data.DisabledContextProviders);
        _disabledReverseBuffer = new List<string>(Data.DisabledReverseDesignators);
      }

      bool useGlobalHotkeys = Data.UseGlobalHotkeys;
      int selectionLimit = Data.SelectionLimit;
      bool showContextMenuBadge = Data.ShowContextMenuBadge;
      bool showContextMenuWatermark = Data.ShowContextMenuWatermark;
      bool extendedContextHotkey = Data.ExtendedContextHotkey;
      bool enableShiftClickToolPickup = Data.EnableShiftClickToolPickup;
      bool replaceForbidAllowIcons = Data.ReplaceForbidAllowIcons;
      bool showHaulPlusWorkType = Data.ShowHaulPlusWorkType;
      bool storageSpaceAlert = Data.StorageSpaceAlert;
      bool showFinishOffWorkType = Data.ShowFinishOffWorkType;
      int finishOffMinMeleeSkill = Data.FinishOffMinMeleeSkill;
      bool finishOffUnforbidsDrops = Data.FinishOffUnforbidsDrops;
      bool enableDraftedHunt = Data.EnableDraftedHunt;
      bool draftedHuntFinishDowned = Data.DraftedHuntFinishDowned;
      bool draftedHuntDesignatedOnly = Data.DraftedHuntDesignatedOnly;
      bool draftedHuntUnforbidPrey = Data.DraftedHuntUnforbidPrey;
      int stripMineHorizontalSpacing = Data.StripMineHorizontalSpacing;
      int stripMineVerticalSpacing = Data.StripMineVerticalSpacing;
      bool stripMineShowWindow = Data.StripMineShowWindow;
      bool stripMineVariableOffset = Data.StripMineVariableOffset;
      int maxConnectedMineCells = Data.MaxConnectedMineCellsLimit;

      Scribe_Values.Look(ref useGlobalHotkeys, "useGlobalHotkeys", true);
      Scribe_Values.Look(ref selectionLimit, "selectionLimit", 80);
      Scribe_Values.Look(ref showContextMenuBadge, "showContextMenuBadge", true);
      Scribe_Values.Look(ref showContextMenuWatermark, "showContextMenuWatermark", false);
      Scribe_Values.Look(ref extendedContextHotkey, "extendedContextHotkey", true);
      Scribe_Values.Look(ref enableShiftClickToolPickup, "enableShiftClickToolPickup", true);
      Scribe_Values.Look(ref replaceForbidAllowIcons, "replaceForbidAllowIcons", true);
      Scribe_Values.Look(ref showHaulPlusWorkType, "showHaulPlusWorkType", true);
      Scribe_Values.Look(ref storageSpaceAlert, "storageSpaceAlert", true);
      Scribe_Values.Look(ref showFinishOffWorkType, "showFinishOffWorkType", false);
      Scribe_Values.Look(ref finishOffMinMeleeSkill, "finishOffMinMeleeSkill", 5);
      Scribe_Values.Look(ref finishOffUnforbidsDrops, "finishOffUnforbidsDrops", true);
      Scribe_Values.Look(ref enableDraftedHunt, "enableDraftedHunt", true);
      Scribe_Values.Look(ref draftedHuntFinishDowned, "draftedHuntFinishDowned", true);
      Scribe_Values.Look(ref draftedHuntDesignatedOnly, "draftedHuntDesignatedOnly", false);
      Scribe_Values.Look(ref draftedHuntUnforbidPrey, "draftedHuntUnforbidPrey", true);
      Scribe_Values.Look(ref stripMineHorizontalSpacing, "stripMineHorizontalSpacing", 3);
      Scribe_Values.Look(ref stripMineVerticalSpacing, "stripMineVerticalSpacing", 3);
      Scribe_Values.Look(ref stripMineShowWindow, "stripMineShowWindow", true);
      Scribe_Values.Look(ref stripMineVariableOffset, "stripMineVariableOffset", true);
      Scribe_Values.Look(ref maxConnectedMineCells, "maxConnectedMineCells", 500);

      Scribe_Collections.Look(ref _disabledToolsBuffer, "disabledTools", LookMode.Value);
      Scribe_Collections.Look(ref _disabledProvidersBuffer, "disabledContextProviders", LookMode.Value);
      Scribe_Collections.Look(ref _disabledReverseBuffer, "disabledReverseDesignators", LookMode.Value);

      if (Scribe.mode == LoadSaveMode.LoadingVars || Scribe.mode == LoadSaveMode.PostLoadInit)
      {
        Data.UseGlobalHotkeys = useGlobalHotkeys;
        Data.SelectionLimit = selectionLimit;
        Data.ShowContextMenuBadge = showContextMenuBadge;
        Data.ShowContextMenuWatermark = showContextMenuWatermark;
        Data.ExtendedContextHotkey = extendedContextHotkey;
        Data.EnableShiftClickToolPickup = enableShiftClickToolPickup;
        Data.ReplaceForbidAllowIcons = replaceForbidAllowIcons;
        Data.ShowHaulPlusWorkType = showHaulPlusWorkType;
        Data.StorageSpaceAlert = storageSpaceAlert;
        Data.ShowFinishOffWorkType = showFinishOffWorkType;
        Data.FinishOffMinMeleeSkill = finishOffMinMeleeSkill;
        Data.FinishOffUnforbidsDrops = finishOffUnforbidsDrops;
        Data.EnableDraftedHunt = enableDraftedHunt;
        Data.DraftedHuntFinishDowned = draftedHuntFinishDowned;
        Data.DraftedHuntDesignatedOnly = draftedHuntDesignatedOnly;
        Data.DraftedHuntUnforbidPrey = draftedHuntUnforbidPrey;
        Data.StripMineHorizontalSpacing = stripMineHorizontalSpacing;
        Data.StripMineVerticalSpacing = stripMineVerticalSpacing;
        Data.StripMineShowWindow = stripMineShowWindow;
        Data.StripMineVariableOffset = stripMineVariableOffset;
        Data.MaxConnectedMineCellsLimit = maxConnectedMineCells;

        CopySet(_disabledToolsBuffer, Data.DisabledTools);
        CopySet(_disabledProvidersBuffer, Data.DisabledContextProviders);
        CopySet(_disabledReverseBuffer, Data.DisabledReverseDesignators);
        Data.ClampAll();
      }
    }

    private static void CopySet(List<string>? source, HashSet<string> target)
    {
      target.Clear();
      if (source == null)
      {
        return;
      }
      for (int i = 0; i < source.Count; i++)
      {
        string entry = source[i];
        if (!string.IsNullOrEmpty(entry))
        {
          target.Add(entry);
        }
      }
    }
  }
}
