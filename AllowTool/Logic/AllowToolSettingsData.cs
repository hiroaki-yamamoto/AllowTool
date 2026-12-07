namespace AllowTool.Logic
{
  /// <summary>
  /// Thread-safe store for mod configuration values enforcing valid ranges and
  /// defaults independently of RimWorld's Scribe runtime for deterministic testing.
  /// </summary>
  public sealed class AllowToolSettingsData
  {
    /// <summary>Minimum allowed selection limit for Select Similar.</summary>
    public const int MinSelectionLimit = 10;

    /// <summary>Maximum allowed selection limit for Select Similar.</summary>
    public const int MaxSelectionLimit = 500;

    /// <summary>Minimum allowed Melee skill threshold for Finish Off.</summary>
    public const int MinFinishOffMeleeSkill = 0;

    /// <summary>Maximum allowed Melee skill threshold for Finish Off.</summary>
    public const int MaxFinishOffMeleeSkill = 20;

    /// <summary>Minimum allowed Strip Mine pitch (pillar + 1 shaft).</summary>
    public const int MinStripMineSpacing = 2;

    /// <summary>Maximum allowed Strip Mine pitch (pillar + 1 shaft).</summary>
    public const int MaxStripMineSpacing = 10;

    /// <summary>Minimum safety cap for Mine Connected BFS.</summary>
    public const int MinConnectedMineCells = 50;

    /// <summary>Maximum safety cap for Mine Connected BFS.</summary>
    public const int MaxConnectedMineCells = 2000;

    private readonly object _gate = new object();

    private volatile bool _useGlobalHotkeys = true;
    private volatile int _selectionLimit = 80;
    private volatile bool _showContextMenuBadge = true;
    private volatile bool _showContextMenuWatermark;
    private volatile bool _extendedContextHotkey = true;
    private volatile bool _enableShiftClickToolPickup = true;
    private volatile bool _replaceForbidAllowIcons = true;
    private volatile bool _showHaulPlusWorkType = true;
    private volatile bool _storageSpaceAlert = true;
    private volatile bool _showFinishOffWorkType;
    private volatile int _finishOffMinMeleeSkill = 5;
    private volatile bool _finishOffUnforbidsDrops = true;
    private volatile bool _enableDraftedHunt = true;
    private volatile bool _draftedHuntFinishDowned = true;
    private volatile bool _draftedHuntDesignatedOnly;
    private volatile bool _draftedHuntUnforbidPrey = true;
    private volatile int _stripMineHorizontalSpacing = 3;
    private volatile int _stripMineVerticalSpacing = 3;
    private volatile bool _stripMineShowWindow = true;
    private volatile bool _stripMineVariableOffset = true;
    private volatile int _maxConnectedMineCells = 500;

    /// <summary>Gets or sets whether tool hotkeys work outside Architect.</summary>
    public bool UseGlobalHotkeys
    {
      get => _useGlobalHotkeys;
      set => _useGlobalHotkeys = value;
    }

    /// <summary>Gets or sets the max number of items selected by Select Similar.</summary>
    public int SelectionLimit
    {
      get => _selectionLimit;
      set => _selectionLimit = Clamp(value, MinSelectionLimit, MaxSelectionLimit);
    }

    /// <summary>Gets or sets whether extended designators display the mouse badge.</summary>
    public bool ShowContextMenuBadge
    {
      get => _showContextMenuBadge;
      set => _showContextMenuBadge = value;
    }

    /// <summary>Gets or sets whether context FloatMenus show a watermark.</summary>
    public bool ShowContextMenuWatermark
    {
      get => _showContextMenuWatermark;
      set => _showContextMenuWatermark = value;
    }

    /// <summary>Gets or sets whether the context hotkey works on selected items.</summary>
    public bool ExtendedContextHotkey
    {
      get => _extendedContextHotkey;
      set => _extendedContextHotkey = value;
    }

    /// <summary>Gets or sets whether Shift-clicking a reverse gizmo picks up the tool.</summary>
    public bool EnableShiftClickToolPickup
    {
      get => _enableShiftClickToolPickup;
      set => _enableShiftClickToolPickup = value;
    }

    /// <summary>Gets or sets whether Allow/Forbid use the clean-room icons.</summary>
    public bool ReplaceForbidAllowIcons
    {
      get => _replaceForbidAllowIcons;
      set => _replaceForbidAllowIcons = value;
    }

    /// <summary>Gets or sets whether the Haul+ WorkType column is visible.</summary>
    public bool ShowHaulPlusWorkType
    {
      get => _showHaulPlusWorkType;
      set => _showHaulPlusWorkType = value;
    }

    /// <summary>Gets or sets whether the urgent haul no-storage alert is shown.</summary>
    public bool StorageSpaceAlert
    {
      get => _storageSpaceAlert;
      set => _storageSpaceAlert = value;
    }

    /// <summary>Gets or sets whether the Finish WorkType column is visible.</summary>
    public bool ShowFinishOffWorkType
    {
      get => _showFinishOffWorkType;
      set => _showFinishOffWorkType = value;
    }

    /// <summary>Gets or sets the required Melee skill level for Finish Off.</summary>
    public int FinishOffMinMeleeSkill
    {
      get => _finishOffMinMeleeSkill;
      set => _finishOffMinMeleeSkill = Clamp(
        value, MinFinishOffMeleeSkill, MaxFinishOffMeleeSkill);
    }

    /// <summary>Gets or sets whether Finish Off unforbids corpses and drops.</summary>
    public bool FinishOffUnforbidsDrops
    {
      get => _finishOffUnforbidsDrops;
      set => _finishOffUnforbidsDrops = value;
    }

    /// <summary>Gets or sets whether drafted colonists show the Drafted Hunt gizmo.</summary>
    public bool EnableDraftedHunt
    {
      get => _enableDraftedHunt;
      set => _enableDraftedHunt = value;
    }

    /// <summary>Gets or sets whether Drafted Hunt targets downed wild prey.</summary>
    public bool DraftedHuntFinishDowned
    {
      get => _draftedHuntFinishDowned;
      set => _draftedHuntFinishDowned = value;
    }

    /// <summary>Gets or sets whether Drafted Hunt only targets Hunt-designated animals.</summary>
    public bool DraftedHuntDesignatedOnly
    {
      get => _draftedHuntDesignatedOnly;
      set => _draftedHuntDesignatedOnly = value;
    }

    /// <summary>Gets or sets whether Drafted Hunt unforbids killed prey corpses.</summary>
    public bool DraftedHuntUnforbidPrey
    {
      get => _draftedHuntUnforbidPrey;
      set => _draftedHuntUnforbidPrey = value;
    }

    /// <summary>Gets or sets the horizontal Strip Mine grid pitch.</summary>
    public int StripMineHorizontalSpacing
    {
      get => _stripMineHorizontalSpacing;
      set => _stripMineHorizontalSpacing = Clamp(
        value, MinStripMineSpacing, MaxStripMineSpacing);
    }

    /// <summary>Gets or sets the vertical Strip Mine grid pitch.</summary>
    public int StripMineVerticalSpacing
    {
      get => _stripMineVerticalSpacing;
      set => _stripMineVerticalSpacing = Clamp(
        value, MinStripMineSpacing, MaxStripMineSpacing);
    }

    /// <summary>Gets or sets whether the Strip Mine dialog opens on tool pickup.</summary>
    public bool StripMineShowWindow
    {
      get => _stripMineShowWindow;
      set => _stripMineShowWindow = value;
    }

    /// <summary>Gets or sets whether Strip Mine anchors the grid to drag start.</summary>
    public bool StripMineVariableOffset
    {
      get => _stripMineVariableOffset;
      set => _stripMineVariableOffset = value;
    }

    /// <summary>Gets or sets the BFS cell cap for Mine Connected Ores.</summary>
    public int MaxConnectedMineCellsLimit
    {
      get => _maxConnectedMineCells;
      set => _maxConnectedMineCells = Clamp(
        value, MinConnectedMineCells, MaxConnectedMineCells);
    }

    /// <summary>
    /// Tracks disabled tool identifiers so new tools default to enabled.
    /// Prefer the thread-safe helper methods for concurrent access.
    /// </summary>
    public HashSet<string> DisabledTools { get; } =
      new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// Tracks disabled context menu provider identifiers (default enabled).
    /// Prefer the thread-safe helper methods for concurrent access.
    /// </summary>
    public HashSet<string> DisabledContextProviders { get; } =
      new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// Tracks disabled reverse designator identifiers (default enabled).
    /// Prefer the thread-safe helper methods for concurrent access.
    /// </summary>
    public HashSet<string> DisabledReverseDesignators { get; } =
      new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// Clamps all numeric fields to their valid specification bounds.
    /// </summary>
    public void ClampAll()
    {
      SelectionLimit = _selectionLimit;
      FinishOffMinMeleeSkill = _finishOffMinMeleeSkill;
      StripMineHorizontalSpacing = _stripMineHorizontalSpacing;
      StripMineVerticalSpacing = _stripMineVerticalSpacing;
      MaxConnectedMineCellsLimit = _maxConnectedMineCells;
    }

    /// <summary>
    /// Checks whether a given Architect tool identifier is enabled.
    /// </summary>
    /// <param name="toolId">Unique tool identifier.</param>
    /// <returns><c>true</c> if enabled; otherwise <c>false</c>.</returns>
    public bool IsToolEnabled(string toolId) => IsEnabledInSet(DisabledTools, toolId);

    /// <summary>
    /// Enables or disables a specific Architect tool identifier.
    /// </summary>
    /// <param name="toolId">Unique tool identifier.</param>
    /// <param name="enabled">Desired enabled state.</param>
    public void SetToolEnabled(string toolId, bool enabled) =>
      SetEnabledInSet(DisabledTools, toolId, enabled);

    /// <summary>
    /// Checks whether a given context menu provider identifier is enabled.
    /// </summary>
    /// <param name="providerId">Unique context provider identifier.</param>
    /// <returns><c>true</c> if enabled; otherwise <c>false</c>.</returns>
    public bool IsContextProviderEnabled(string providerId) =>
      IsEnabledInSet(DisabledContextProviders, providerId);

    /// <summary>
    /// Enables or disables a specific context menu provider identifier.
    /// </summary>
    /// <param name="providerId">Unique context provider identifier.</param>
    /// <param name="enabled">Desired enabled state.</param>
    public void SetContextProviderEnabled(string providerId, bool enabled) =>
      SetEnabledInSet(DisabledContextProviders, providerId, enabled);

    /// <summary>
    /// Checks whether a given reverse designator identifier is enabled.
    /// </summary>
    /// <param name="reverseId">Unique reverse designator identifier.</param>
    /// <returns><c>true</c> if enabled; otherwise <c>false</c>.</returns>
    public bool IsReverseDesignatorEnabled(string reverseId) =>
      IsEnabledInSet(DisabledReverseDesignators, reverseId);

    /// <summary>
    /// Enables or disables a specific reverse designator identifier.
    /// </summary>
    /// <param name="reverseId">Unique reverse designator identifier.</param>
    /// <param name="enabled">Desired enabled state.</param>
    public void SetReverseDesignatorEnabled(string reverseId, bool enabled) =>
      SetEnabledInSet(DisabledReverseDesignators, reverseId, enabled);

    /// <summary>
    /// Returns a thread-safe snapshot list of disabled tool identifiers.
    /// </summary>
    public List<string> GetDisabledToolsSnapshot() => CopySetToList(DisabledTools);

    /// <summary>
    /// Returns a thread-safe snapshot list of disabled context provider identifiers.
    /// </summary>
    public List<string> GetDisabledContextProvidersSnapshot() =>
      CopySetToList(DisabledContextProviders);

    /// <summary>
    /// Returns a thread-safe snapshot list of disabled reverse designator identifiers.
    /// </summary>
    public List<string> GetDisabledReverseDesignatorsSnapshot() =>
      CopySetToList(DisabledReverseDesignators);

    /// <summary>
    /// Replaces disabled tool identifiers atomically under lock.
    /// </summary>
    /// <param name="entries">Identifiers to mark disabled, or null to clear.</param>
    public void ReplaceDisabledTools(IReadOnlyList<string>? entries) =>
      ReplaceSet(DisabledTools, entries);

    /// <summary>
    /// Replaces disabled context provider identifiers atomically under lock.
    /// </summary>
    /// <param name="entries">Identifiers to mark disabled, or null to clear.</param>
    public void ReplaceDisabledContextProviders(IReadOnlyList<string>? entries) =>
      ReplaceSet(DisabledContextProviders, entries);

    /// <summary>
    /// Replaces disabled reverse designator identifiers atomically under lock.
    /// </summary>
    /// <param name="entries">Identifiers to mark disabled, or null to clear.</param>
    public void ReplaceDisabledReverseDesignators(IReadOnlyList<string>? entries) =>
      ReplaceSet(DisabledReverseDesignators, entries);

    /// <summary>
    /// Resets all settings values and toggle sets back to defaults.
    /// </summary>
    public void ResetToDefaults()
    {
      lock (_gate)
      {
        UseGlobalHotkeys = true;
        SelectionLimit = 80;
        ShowContextMenuBadge = true;
        ShowContextMenuWatermark = false;
        ExtendedContextHotkey = true;
        EnableShiftClickToolPickup = true;
        ReplaceForbidAllowIcons = true;
        ShowHaulPlusWorkType = true;
        StorageSpaceAlert = true;
        ShowFinishOffWorkType = false;
        FinishOffMinMeleeSkill = 5;
        FinishOffUnforbidsDrops = true;
        EnableDraftedHunt = true;
        DraftedHuntFinishDowned = true;
        DraftedHuntDesignatedOnly = false;
        DraftedHuntUnforbidPrey = true;
        StripMineHorizontalSpacing = 3;
        StripMineVerticalSpacing = 3;
        StripMineShowWindow = true;
        StripMineVariableOffset = true;
        MaxConnectedMineCellsLimit = 500;
        DisabledTools.Clear();
        DisabledContextProviders.Clear();
        DisabledReverseDesignators.Clear();
      }
    }

    private bool IsEnabledInSet(HashSet<string> disabledSet, string id)
    {
      if (string.IsNullOrEmpty(id))
      {
        return false;
      }
      lock (_gate)
      {
        return !disabledSet.Contains(id);
      }
    }

    private void SetEnabledInSet(HashSet<string> disabledSet, string id, bool enabled)
    {
      if (string.IsNullOrEmpty(id))
      {
        return;
      }
      lock (_gate)
      {
        if (enabled)
        {
          disabledSet.Remove(id);
        }
        else
        {
          disabledSet.Add(id);
        }
      }
    }

    private List<string> CopySetToList(HashSet<string> source)
    {
      lock (_gate)
      {
        return new List<string>(source);
      }
    }

    private void ReplaceSet(HashSet<string> target, IReadOnlyList<string>? source)
    {
      lock (_gate)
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

    private static int Clamp(int value, int min, int max)
    {
      if (value < min)
      {
        return min;
      }
      return value > max ? max : value;
    }
  }
}
