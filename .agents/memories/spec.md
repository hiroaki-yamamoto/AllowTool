---
id: spec
title: AllowTool Clean-Room Technical Specification
content: Complete clean-room functional, architectural, asset, and verification specification for AllowTool (RimWorld 1.7+), synchronized with the refactored implementation
---

# AllowTool Clean-Room Specification

## 1. Document Metadata & Protocol Conformance

| Field | Value |
| --- | --- |
| Document ID | `spec` |
| Source Requirements | [requirements.md](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/.agents/memories/requirements.md) |
| Reference Baseline | Legacy AllowTool (`UnlimitedHugs.AllowTool` v3.14.0, Workshop ID `761421485`) |
| Target Platform | RimWorld 1.7+ (`Krafs.Rimworld.Ref` `1.7.5028`) |
| Runtime / SDK | `.NET 10.0` (`net10.0`), `Lib.Harmony` `3.0.0-rc.10` (`ExcludeAssets="runtime"`), `xUnit` `2.9.3` (tests) |
| Status | Implemented & Verified |

### 1.1 Normative Keywords

The keywords **MUST**, **MUST NOT**, **SHOULD**, **SHOULD NOT**, and **MAY** in this specification are to be interpreted as normative requirements for implementation and verification.

---

## 2. Scope, Constraints & Architectural Differentiation

### 2.1 Functional Scope

Achieve functional parity with legacy AllowTool (`761421485`) for RimWorld 1.7+ using an independent clean-room design:

- **8 Custom Architect Orders Designators** (replacing vanilla `Designator_Forbid` and `Designator_Unforbid`): `Allow`, `Forbid`, `AllowAll`, `SelectSimilar`, `HaulUrgently`, `FinishOff`, `HarvestFullyGrown`, and `StripMine`
- **4 Reverse Designators** (selected-thing command Gizmos): `SelectSimilar`, `HaulUrgently`, `FinishOff`, `HarvestFullyGrown`
- **Designator Context Menu Framework**: Right-click `FloatMenu` actions across 14 toggleable providers (6 custom + 8 vanilla `Orders` designators: `Mine`, `Haul`, `Strip`, `Harvest`, `HarvestWood`, `Cut`, `Hunt`, `Cancel`), optional mouse badge overlay, optional menu watermark, `Context Action` (`=`) hotkey (including extended mode when items are selected), and Shift-click reverse gizmo tool pickup
- **Shared Hotkey Preservation**: Prevents RimWorld's `TimeControls.DoTimeControlsGUI` from swallowing shared `KeyDown` bindings (such as `Home` for Allow Everything) before AllowTool processes them
- **2 WorkTypes & WorkGivers**: `HaulingUrgent` (`Haul+`) and `FinishingOff` (`Finish`), plus `JobDriver_FinishOff`, `UrgentHaulJobSelector` synchronization, optional *Pick Up And Haul* soft interop, and custom right-click `FloatMenu` Finish Off option
- **Drafted Hunt**: Drafted-colonist toggle Gizmo with right-click settings menu, throttled automated wildlife targeting, and auto-unforbid on prey kill
- **Strip Mine Configuration Window**: Interactive grid spacing/offset configuration dialog with live drag preview and extra GUI configure button
- **Storage Space Alert**: Notification alert when `HaulUrgently` items have no reachable valid storage
- **Loading Tips & Localization**: `TipSetDef` tips (`1.7/Defs/TipSetDefs/AllowToolTips.xml`) and keyed English translation strings
- **Native Mod Settings & KeyBindings**: Full per-tool, per-context-provider, per-reverse-designator, numeric, and behavioral configuration with reset-to-defaults

### 2.2 Hard Constraints

| ID | Constraint | Source |
| --- | --- | --- |
| `CON-01` | **No HugsLib Dependency**: Including HugsLib (`818773962`) as a dependency, package reference, or XML `UpdateFeatureDef` is strictly **prohibited**. All mod bootstrapping, settings persistence, UI, and ticking MUST use native RimWorld APIs (`Verse.Mod`, `Verse.ModSettings`, `MapComponent`, `[StaticConstructorOnStartup]`) and `Lib.Harmony`. | `requirements.md` |
| `CON-02` | **Clean-Room Implementation**: Source code MUST NOT be copied or decompiled into the implementation. Behavior MUST be realized via a distinct, modern architecture. | `requirements.md` |
| `CON-03` | **No Copied Resources**: Copying textures or audio files from the legacy mod is strictly **prohibited**. All PNG textures MUST be newly generated; all audio MUST reuse existing vanilla RimWorld `SoundDef`s (zero `.wav`/`.ogg` files shipped). | `requirements.md` |
| `CON-04` | **No Runtime Reflection**: Avoid `System.Reflection`, `Activator.CreateInstance`, assembly scanning, and `AccessTools` field reflection. Use compile-time typed registries (`ToolRegistry`, `TypedActionRegistry<TAction>`), `[DefOf]` bindings (`AllowToolDefOf`), and public `DefDatabase` lookups (the sole private-method Harmony patch target is `ReverseDesignatorDatabase.InitDesignators`). | Skill Rules |
| `CON-05` | **Thread-Safe & Complexity-Bounded**: Shared registries, settings, trackers, and lazy caches MUST be thread-safe (`ConcurrentDictionary`, `ImmutableArray`, `volatile`, explicit locks, `Interlocked`, or `[ThreadStatic]` buffers). Avoid $O(W \times H)$ full-map scans in tick/WorkGiver paths and prefer bounded/indexed algorithms (`general/SKILL.md`, `refactoring/SKILL.md`). | Skill Rules |

### 2.3 Clean-Room Architectural Differences from Legacy

| Subsystem | Legacy Approach (`761421485`) | Clean-Room Approach (This Spec) |
| --- | --- | --- |
| Mod Lifecycle & Settings | HugsLib `ModBase`, `ModSettingsPack`, `UpdateFeatureDef` (`News/`) | Native `AllowToolMod` (`Verse.Mod`) + `AllowToolSettings` (`Verse.ModSettings`) + `AllowToolSettingsWindowRenderer` (SRP UI separation) + `AllowToolStartup` (`[StaticConstructorOnStartup]`) + `AllowToolMapComponent` (`MapComponent`); pure settings model in `AllowTool.Logic.AllowToolSettingsData` |
| Designator Defs & Hierarchy | Custom `AllowTool.ThingDesignatorDef` & `AllowTool.ReverseDesignatorDef` XML schemas instantiated via reflection | Standard `Designator` subclasses (`Designator_AllowToolBase`, `Designator_ForbiddableBase`) registered via strongly-typed compile-time `ToolRegistry` (`ToolDescriptor`, `ContextProviderDescriptor`, `ReverseDesignatorDescriptor`); reverse designators injected via `ReverseDesignatorPatches` + `ReverseDesignatorInjector` |
| Orders Menu Patching | Fragile positional `xpath` (`li[13]`) in `Patches/AllowToolDesignators.xml` | Anchored XML patch (`Patches/OrdersDesignators.xml`) prepending all 8 custom designators before `Designator_Unforbid` by exact `text()` match, then removing vanilla `Designator_Unforbid` and `Designator_Forbid` |
| Context Action Discovery | Reflection-based provider discovery & HugsLib hook dispatch | Explicit thread-safe `TypedActionRegistry<ContextAction>` (`ConcurrentDictionary<Type, ImmutableArray<ContextAction>>`) wrapped by `ContextActionRegistry`, initialized once via `ContextActionProviders.RegisterAll()` (`Interlocked.Exchange`), backed by group-indexed `MapTargetQuery` helpers |
| WorkType Visibility | Static XML `<visible>` flag requiring full game restart | Dynamic runtime `WorkTypeVisibilityManager` updating `WorkTypeDef.visible` and `PawnTableDefOf.Work.columns` (priority-ordered) and notifying `MainTabWindow_Work` on startup and settings save |
| Audio FX | Custom `Sounds/metalGlint.wav` + `AllowToolMetalGlint` `SoundDef` | Vanilla `SoundDefOf` reuse (`MeleeHit_Metal_Sharp`, `Tick_High`, `Tick_Low`, `ThingSelected`, `Designate_*`, `Click`, `Checkbox_TurnedOn/Off`) |
| Texture Organization | Flat `Textures/*.png` root namespace | Scoped `Textures/AllowTool/UI/...` hierarchy with newly generated PNGs preloaded in `AllowToolTextures` |

---

## 3. System Architecture & Mod Layout

### 3.1 Project & Dependency Configuration

- **Solution**: [AllowTool.slnx](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/AllowTool.slnx)
- **Mod Project**: [AllowTool.csproj](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/AllowTool/AllowTool.csproj) (`net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `Version=1.7`)
  - **Packages**: `Krafs.Rimworld.Ref` (`1.7.5028`), `Lib.Harmony` (`3.0.0-rc.10`, `ExcludeAssets="runtime"`)
  - **Release Output**: `../1.7/Assemblies/AllowTool.dll` (`DebugType=embedded`, `Optimize=true`, `AppendTargetFrameworkToOutputPath=false`, `AppendRuntimeIdentifierToOutputPath=false`, `GenerateDependencyFile=false`)
- **Test Project**: [AllowTool.Tests.csproj](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/AllowTool.Tests/AllowTool.Tests.csproj) (`net10.0`, `Nullable=enable`, `ImplicitUsings=enable`)
  - **Packages**: `Microsoft.NET.Test.Sdk` (`17.14.0`), `xunit` (`2.9.3`), `xunit.runner.visualstudio` (`3.0.1`)
- **`About/About.xml`**:
  - `name`: `Allow Tool (Re-implemented)`
  - `packageId`: `hyamatan.AllowTool` (Harmony instance ID: `AllowTool.CleanRoom`)
  - `modIconPath`: `AllowTool/UI/Badges/ModIcon`
  - `supportedVersions`: `<li>1.7</li>`
  - `modDependencies`: `brrainz.harmony` only
  - `incompatibleWith`: `UnlimitedHugs.AllowTool`
  - `loadAfter`: `Ludeon.RimWorld`, `brrainz.harmony`

### 3.2 RimWorld Mod Directory Layout

```text
AllowTool/
├── About/
│   ├── About.xml
│   └── Preview.png                  # Newly generated preview image
├── AllowTool.slnx
├── AllowTool/                       # Mod C# project (net10.0)
├── AllowTool.Tests/                 # xUnit pure-logic test project (net10.0)
├── LoadFolders.xml                  # v1.7 -> "/" and "1.7"
├── 1.7/
│   ├── Assemblies/
│   │   └── AllowTool.dll
│   └── Defs/
│       └── TipSetDefs/
│           └── AllowToolTips.xml
├── Defs/
│   ├── DesignationDefs/
│   │   └── Designations.xml         # HaulUrgentlyDesignation, FinishOffDesignation
│   ├── EffecterDefs/
│   │   └── AllowToolEffecters.xml   # EffecterWeaponGlint (using vanilla SoundDef)
│   ├── JobDefs/
│   │   └── Jobs.xml                 # FinishOffPawn
│   ├── KeyBindingCategoryDefs/
│   │   └── KeyBindingCategories.xml # AllowTool
│   ├── KeyBindingDefs/
│   │   └── KeyBindings.xml
│   ├── MoteDefs/
│   │   └── AllowToolMotes.xml       # MoteWeaponGlint
│   ├── WorkGiverDefs/
│   │   └── WorkGivers.xml           # HaulUrgently, FinishOff
│   └── WorkTypeDefs/
│       └── WorkTypes.xml            # HaulingUrgent (Haul+), FinishingOff (Finish)
├── Patches/
│   └── OrdersDesignators.xml        # Anchor-based insertion into Orders category
├── Languages/
│   └── English/
│       └── Keyed/
│           └── AllowTool_Keyed.xml
└── Textures/
    └── AllowTool/
        └── UI/
            ├── Designators/         # 64x64 tool & highlight PNGs
            ├── Designations/        # 64x64 world overlay PNGs
            ├── Gizmos/              # 64x64 Drafted Hunt icon
            ├── Motes/               # 64x64 Weapon Glint mote
            └── Badges/              # 16x16 & 32x32 UI badges/watermarks
```

### 3.3 C# Namespace & Responsibility Map

| Namespace | Core Types & Responsibilities |
| --- | --- |
| `AllowTool.Logic` | Pure RimWorld-independent, thread-safe, unit-tested domain logic: `AllowToolSettingsData` (settings store, bounds clamping, thread-safe toggle snapshots), `ConnectedClusterFinder` + `GridCoord` (bounded iterative BFS), `SelectionMatcher` (bounded max-heap closest-first template matcher), `StripMinePatternCalculator` (grid shaft math), `TimeControlsHotkeyPreserver` (shared `KeyDown` restoration logic), `TypedActionRegistry<TAction>` (`ConcurrentDictionary` + `ImmutableArray`), `UrgentHaulJobSelector` (`HasJob`/`CreateJob` synchronization). |
| `AllowTool.Core` | `AllowToolMod` (`Verse.Mod` lifecycle & Harmony bootstrap), `AllowToolSettings` (`Verse.ModSettings` Scribe adapter), `AllowToolSettingsWindowRenderer` (Mod Settings UI layout & scroll/section state), `AllowToolStartup` (`[StaticConstructorOnStartup]` hook), `AllowToolDefOf` (`[DefOf]`), `AllowToolTextures` (preloaded UI textures), `AllowToolMapComponent` (per-map Drafted Hunt ticking & urgent haul cleanup), `ToolRegistry` (`ToolDescriptor`, `ContextProviderDescriptor`, `ReverseDesignatorDescriptor`, `FindOrdersDesignator`), `WorkTypeVisibilityManager` (dynamic Work tab column sync), `SacredPlantFilter` (thread-safe protection for Anima, Gauranlen, Polux, Harbinger, Archean, `warnIfMarkedForCut`, and `CompTreeConnection` plants), `ModifierKeys` (shared Shift/Ctrl/Alt queries). |
| `AllowTool.Designators` | `Designator_AllowToolBase` (visibility gating, `CreateHighlightCellPredicate` hook, custom drag highlights), `Designator_ForbiddableBase` (shared Allow/Forbid base), `Designator_Allow`, `Designator_Forbid`, `Designator_AllowAll`, `Designator_SelectSimilar`, `Designator_HaulUrgently`, `Designator_FinishOff`, `Designator_HarvestFullyGrown`, `Designator_StripMine`, and `Window_StripMine` (interactive grid settings dialog). |
| `AllowTool.Context` | `ContextAction`, `ContextActionRegistry`, `ContextActionProviders` (14 built-in providers using indexed `MapTargetQuery`), `ContextActionExecutor` (`FloatMenu` builder & `=` hotkey dispatcher), `MapTargetQuery` (mutation-safe visible/home/map/`ThingRequestGroup`/pawn traversal), `ReverseDesignatorInjector`, `DesignatorBadgeRenderer`, `GlobalHotkeyHandler`. |
| `AllowTool.Work` | `WorkGiver_HaulUrgently`, `WorkGiver_FinishOff`, `JobDriver_FinishOff`, `Alert_UrgentHaulNoStorage`, `PickUpAndHaulBridge` (thread-safe optional soft interop via `DefDatabase<WorkGiverDef>.GetNamedSilentFail("HaulToInventory")`). |
| `AllowTool.Combat` | `DraftedHuntTracker` (synchronized per-map `HashSet<int>` of enabled pawn `thingIDNumber`s persisted via Scribe, with $O(H)$ `RetainOnly` pruning), `DraftedHuntEvaluator` (thread-local buffered, single-pass prey acquisition), `DraftedHuntGizmoProvider`. |
| `AllowTool.Patches` | Minimal Harmony patches: `DesignatorPatches` (context menu `RightClickFloatMenuOptions`, `GizmoOnGUI` badge, Shift-click `CreateReverseDesignationGizmo` tool pickup), `ReverseDesignatorPatches` (`ReverseDesignatorDatabase.InitDesignators`), `PawnPatches` (`Pawn.GetGizmos` lazy iterator append, `Pawn.Kill` Drafted Hunt prey auto-unforbid), `FloatMenuPatches` (`FloatMenuMakerMap.GetOptions` Finish Off order, `FloatMenu` constructor & `DoWindowContents` watermark), `UIRootPatches` (`UIRoot_Play.UIRootOnGUI` global/context hotkeys), `TimeControlsPatches` (`TimeControls.DoTimeControlsGUI` shared hotkey preservation). |

---

## 4. Functional Specifications

### 4.1 Allow, Forbid & Allow Everything (`FR-ALLOW`)

| ID | Behavior Specification |
| --- | --- |
| `FR-ALLOW-01` | **`Designator_Allow` (`Z` key)**: Subclasses `Designator_ForbiddableBase`. Drag-designates all un-fogged spawned things with `CompForbiddable` where `Forbidden == true`, setting `Forbidden = false`. Plays `SoundDefOf.Tick_High`. Reports count via `AllowTool_Allow_AreaSuccess` / `AllowTool_Allow_AreaFailure`. |
| `FR-ALLOW-02` | **`Designator_Forbid` (`End` key)**: Subclasses `Designator_ForbiddableBase`. Drag-designates all un-fogged spawned forbiddable things where `Forbidden == false`, setting `Forbidden = true`. Plays `SoundDefOf.Tick_Low`. Reports count via `AllowTool_Forbid_AreaSuccess` / `AllowTool_Forbid_AreaFailure`. |
| `FR-ALLOW-03` | **`Designator_Allow` / `Designator_Forbid` Context Actions**: Right-clicking (or pressing `ContextAction`) offers **Allow all visible things** / **Forbid all visible things**, operating over `Find.CameraDriver.CurrentViewRect.ClipInsideMap(map)`. |
| `FR-ALLOW-04` | **`Designator_AllowAll` (`Home` key)**: Instant non-drag command (executes in `ProcessInput`) unforbidding all un-fogged forbidden things across the active map. Default excludes buildings and non-fresh corpses (`corpse.GetRotStage() != RotStage.Fresh`). **Modifiers**: Holding `Ctrl`/`Command` includes buildings; holding `Shift` includes rotting/dessicated corpses. |
| `FR-ALLOW-05` | **Icon Replacement Toggle**: `AllowToolSettingsData.ReplaceForbidAllowIcons` controls whether `Designator_Allow` and `Designator_Forbid` render the custom clean-room icons (`AllowToolTextures.Allow` / `Forbid`) or vanilla `TexCommand.ForbidOff` / `TexCommand.ForbidOn`. |

### 4.2 Select Similar (`FR-SELECT`)

| ID | Behavior Specification |
| --- | --- |
| `FR-SELECT-01` | **Two-Phase & Pre-Selected Modes**: If `Find.Selector.SelectedObjectsListForReading` contains >= 1 spawned selectable `Thing`, dragging selects un-fogged selectable Things matching any template's `(ThingDef.defName, Stuff?.defName)`. If nothing is selected, cursor displays `AllowTool_SelectSimilar_CursorNeedConstraint` and clicking picks an initial template Thing before dragging. |
| `FR-SELECT-02` | **Modifier Keys**: Holding `Shift` preserves/appends to the existing selection; holding `Alt` bypasses `AllowToolSettingsData.SelectionLimit`. |
| `FR-SELECT-03` | **Bounded Selection & Closest-First Truncation**: Enforce `AllowToolSettingsData.SelectionLimit` (default `80`, range `10..500`). When candidates exceed `limit` (and `Alt` is not held), `SelectionMatcher.SelectMatching` selects the $K$ closest items to the drag centroid (or camera center for context actions) using a bounded max-heap in $O(M \log K)$ time and $O(K)$ space (preserving input order for equal distances) and displays `AllowTool_SelectSimilar_Truncated`. Drag highlight rendering hoists template `HashSet` construction once per frame via `CreateHighlightCellPredicate`. |
| `FR-SELECT-04` | **Context Menu Scopes**: Right-clicking `Designator_SelectSimilar` provides: *Select similar things on map*, *Select similar things in visible area*, and *Select similar things in home area*. |
| `FR-SELECT-05` | **Reverse Designator**: When valid Things are selected, display a *Select similar* Gizmo (`ReverseSelectSimilar`) that selects the target and equips `Designator_SelectSimilar`. |

### 4.3 Haul Urgently & `Haul+` (`FR-HAUL`)

| ID | Behavior Specification |
| --- | --- |
| `FR-HAUL-01` | **`Designator_HaulUrgently` (`O` key)**: Dragging or clicking marks un-fogged haulable Things (`thing.def.EverHaulable && thing.Spawned`, not already designated, and `!StoreUtility.IsInValidBestStorage(t)`) with `HaulUrgentlyDesignation`. Automatically unforbids designated items (`ForbidUtility.SetForbidden(t, false, warnOnFail: false)`). |
| `FR-HAUL-02` | **Shift-Interrupt Modifier**: Holding `Shift` while designating `HaulUrgently` (drag, reverse gizmo, or context action) interrupts eligible non-drafted colonists assigned to `HaulingUrgent` who are not on a player-forced job or `JobDefOf.HaulToCell` (`EndCurrentJob(JobCondition.InterruptForced, startNewJob: true)`), guarded against duplicate interruption within a multi-cell drag batch. |
| `FR-HAUL-03` | **`HaulingUrgent` (`Haul+`) WorkType & `WorkGiver_HaulUrgently`**: `WorkTypeDef` (`defName: HaulingUrgent`, `labelShort: Haul+`, `naturalPriority: 1180`, `alwaysStartActive: true`, `requireCapableColonist: true`, `workTags: ManualDumb, Hauling, Commoner, AllWork`). `WorkGiver_HaulUrgently` scans ONLY `map.designationManager.SpawnedDesignationsOfDef(AllowToolDefOf.HaulUrgentlyDesignation)` ($O(D)$). `UrgentHaulJobSelector` keeps `HasJobOnThing` (probing standard `HaulAIUtility.HaulToStorageJob` first and returning probe jobs to `JobMaker.ReturnToPool`, falling back to `PickUpAndHaulBridge`) strictly synchronized with `JobOnThing` (preferring `PickUpAndHaulBridge` and falling back to `HaulAIUtility.HaulToStorageJob`). |
| `FR-HAUL-04` | **Designation Lifecycle Cleanup**: `AllowToolMapComponent` checks active `HaulUrgentlyDesignation` entries every `120` ticks and automatically removes designations on despawned items or items already in `StoreUtility.IsInValidBestStorage`. |
| `FR-HAUL-05` | **Context Actions & Reverse Designator**: Right-clicking offers *Haul visible items urgently* and *Haul all map items urgently* (indexed via `ThingRequestGroup.HaulableEver`). Reverse designator shows on selected haulable items. |
| `FR-HAUL-06` | **`Alert_UrgentHaulNoStorage`**: When `AllowToolSettingsData.StorageSpaceAlert` is `true`, displays a RimWorld `Alert` (`AlertPriority.Medium`) whenever spawned `HaulUrgentlyDesignation` items exist on player-home or colonist-occupied maps that lack any valid reachable storage cell (`!StoreUtility.TryFindBestBetterStoreCellFor(...)`), listing up to 12 item labels with an overflow summary (`... +N`). |

### 4.4 Finish Off (`FR-FINISH`)

| ID | Behavior Specification |
| --- | --- |
| `FR-FINISH-01` | **`Designator_FinishOff` & Reverse Designator**: Marks un-fogged downed living pawns (`pawn.Spawned && !pawn.Dead && pawn.Downed`) with `FinishOffDesignation`. Default excludes colonists, prisoners/slaves of colony, hosted pawns (`HostFaction == Faction.OfPlayer`), and non-hostile faction pawns (`IsFriendlyOrColonyPawn`). Holding `Shift` includes friendly/colony pawns. Reverse designator appears on selected downed pawns. |
| `FR-FINISH-02` | **Melee Skill & Capability Rules**: Requires a colonist not incapable of `WorkTags.Violent` whose `Melee` skill level is `>= AllowToolSettingsData.FinishOffMinMeleeSkill` (default `5`, range `0..20`; threshold `0` permits any violent-capable colonist). |
| `FR-FINISH-03` | **`FinishingOff` WorkType & Direct Right-Click Menu**: `WorkTypeDef` (`defName: FinishingOff`, `labelShort: Finish`, `naturalPriority: 1140`, `visible: false` by default, `alwaysStartActive: true`, `requireCapableColonist: false`, `relevantSkills: Melee`, `workTags: Violent, Commoner, AllWork`), toggleable via `ShowFinishOffWorkType`. `WorkGiver_FinishOff` (`directOrderable: false`) scans `FinishOffDesignation` in $O(D)$. `FloatMenuPatches` postfixes `FloatMenuMakerMap.GetOptions` for single selected player colonists to add `"Finish off {0}"`, disabled with reasons for insufficient melee skill (`AllowTool_FloatMenu_FinishOff_LowSkill`), undesignated friendly targets without Shift (`AllowTool_FloatMenu_FinishOff_Friendly`), or unreachability (`AllowTool_FloatMenu_FinishOff_CannotReach`). |
| `FR-FINISH-04` | **`JobDriver_FinishOff` & FX**: Pawn walks adjacent (`PathEndMode.Touch`), waits `15` ticks with progress bar (`WithProgressBarToilDelay`), triggers `EffecterWeaponGlint` (`MoteWeaponGlint` + vanilla `SoundDefOf.MeleeHit_Metal_Sharp`), removes `FinishOffDesignation`, kills the target via `DamageInfo(DamageDefOf.Cut, 99999f, 999f, -1f, pawn)`, and when `AllowToolSettingsData.FinishOffUnforbidsDrops` is `true`, unforbids the resulting corpse and `EverHaulable` items in the surrounding 3x3 cells. |
| `FR-FINISH-05` | **Context Action**: Right-clicking `Designator_FinishOff` offers *Finish off all downed creatures* (respecting `Shift` for friendly/colony pawns). |

### 4.5 Harvest Fully Grown & Sacred Plant Protection (`FR-HARVEST`)

| ID | Behavior Specification |
| --- | --- |
| `FR-HARVEST-01` | **`Designator_HarvestFullyGrown`**: Marks mature harvestable plants (`plant.HarvestableNow && plant.LifeStage == PlantLifeStage.Mature && plant.Growth >= 0.999f`) with `DesignationDefOf.HarvestPlant`, removing any conflicting `DesignationDefOf.CutPlant` on the plant. **Modifiers**: `Shift` (without `Ctrl`) filters to non-tree plants only; `Ctrl`/`Command` (without `Shift`) filters to trees only. |
| `FR-HARVEST-02` | **Sacred / Special Plant Protection**: Automated bulk/drag tools (`Designator_HarvestFullyGrown`, plus context actions on `Harvest`, `HarvestWood`, `Cut`) MUST exclude plants matched by `SacredPlantFilter.IsProtectedSacredPlant`: `Plant_TreeAnima`, `Plant_TreeGauranlen`, `Plant_TreePolux`, `Plant_TreeHarbinger`, `Plant_TreeArchean`, any plant with `def.plant.warnIfMarkedForCut`, or any plant carrying `CompTreeConnection`. |
| `FR-HARVEST-03` | **Context Actions & Reverse Designator**: Right-clicking offers *Harvest fully grown plants on map* (indexed via `ThingRequestGroup.Plant`) and *Harvest fully grown plants in home area*. Reverse designator appears on selected mature eligible plants/trees. |

### 4.6 Strip Mine (`FR-STRIP`)

| ID | Behavior Specification |
| --- | --- |
| `FR-STRIP-01` | **`Designator_StripMine` & `StripMinePatternCalculator`**: Dragging a rectangle computes a cross-shaft mining pattern over un-fogged mineable buildings (`loc.GetFirstMineable(Map) != null`) lacking `DesignationDefOf.Mine` and applies `DesignationDefOf.Mine`. |
| `FR-STRIP-02` | **Grid Math**: Given cell $(x, z)$, spacing $(S_x, S_z)$ clamped to `[2, 10]` (default `3`), and origin $(x_0, z_0)$ (`_dragAnchorCell` when `StripMineVariableOffset == true`, or $(0, 0)$ when `false`): cell is designated iff `PositiveMod(dx, S_x) == 0 || PositiveMod(dz, S_z) == 0`, where `PositiveMod(v, m) = ((v % m) + m) % m`. |
| `FR-STRIP-03` | **`Window_StripMine` Configuration Dialog**: Shown automatically on tool selection when `StripMineShowWindow == true` or when holding `Shift`, and also accessible via the `DoExtraGuiControls` `"Configure grid..."` button. Provides sliders for `Horizontal spacing` and `Vertical spacing` (`2..10`), plus toggles for `Show this window` and `Variable grid offset`. Settings persist on window close. Live drag preview highlights only cells matching `StripMinePatternCalculator`. |

### 4.7 Drafted Hunt (`FR-DHUNT`)

| ID | Behavior Specification |
| --- | --- |
| `FR-DHUNT-01` | **Toggle Gizmo & Right-Click Menu**: When `AllowToolSettingsData.EnableDraftedHunt` is `true`, violent-capable drafted player colonists display a `Command_Toggle` Gizmo (*Drafted hunt*). Right-clicking the Gizmo opens a `FloatMenu` with checkbox options directly toggling and persisting `DraftedHuntFinishDowned`, `DraftedHuntDesignatedOnly`, and `DraftedHuntUnforbidPrey`. |
| `FR-DHUNT-02` | **Target Acquisition**: `AllowToolMapComponent` invokes `DraftedHuntEvaluator.EvaluateMap` every `15` ticks when `DraftedHunt.Count > 0`. Evaluates idle drafted hunters (`!WorkTagIsDisabled(Violent)`, `!pather.Moving`, `!stances.FullBodyBusy`, `CurJobDef == JobDefOf.Wait_Combat`, `!TargetCurrentlyAimingAt.IsValid`, `!PlayerForcedJobNowOrSoon`), prunes stale tracker entries in $O(C + H)$, collects valid wild prey once per map tick (from `DesignationDefOf.Hunt` in $O(D)$ when `DraftedHuntDesignatedOnly` is enabled, or single-pass over `AllPawnsSpawned` otherwise), and targets the closest valid wild animal within `CurrentEffectiveVerb.EffectiveRange`, `CanHitTargetFrom`, and `GenSight.LineOfSight` (excluding mutants, non-hostile faction animals, bonded animals, and fogged cells). |
| `FR-DHUNT-03` | **Downed Finishing & Auto-Unforbid**: When `DraftedHuntFinishDowned == true`, drafted hunters engage downed wild prey. When `DraftedHuntUnforbidPrey == true`, `PawnPatches.Kill_Postfix` automatically unforbids the corpse of any animal killed by a drafted colonist tracked in `AllowToolMapComponent.DraftedHunt`. |

### 4.8 Vanilla Designator Context Actions, Badges & Extended Hotkeys (`FR-EXT`)

| Vanilla / Custom Designator | Context Menu Actions (in display order) |
| --- | --- |
| `Designator_Mine` | *Mine connected ores* (8-way iterative BFS via `ConnectedClusterFinder` from both existing `DesignationDefOf.Mine` resource rock tiles and currently selected mineable tiles, matching exact `ThingDef`, capped at `MaxConnectedMineCellsLimit`), *Select "Strip mine" tool* |
| `Designator_Haul` | *Haul everything* (indexed via `ThingRequestGroup.HaulableEver`) |
| `Designator_Strip` | *Strip all enemies* (downed hostile pawns + hostile pawn corpses via `ThingRequestGroup.Corpse`) |
| `Designator_PlantsHarvest` | *Harvest all plants* (`ThingRequestGroup.Plant`), *Harvest plants in home area* (respecting `SacredPlantFilter`) |
| `Designator_PlantsHarvestWood` | *Chop all wood* (`ThingRequestGroup.Plant`), *Chop all wood in home area* (respecting `SacredPlantFilter`) |
| `Designator_PlantsCut` | *Cut all blighted plants* (`ThingRequestGroup.Plant` + `plant.Blighted`, respecting `SacredPlantFilter`) |
| `Designator_Hunt` | *Hunt all animals* (`ForEachSpawnedPawn`) |
| `Designator_Cancel` | *Cancel all of this type* (cancels map designations matching those on selected things/cells, plus matching `Blueprint` / `Frame` types if selected), *Cancel all building blueprints* (`Blueprint` + `BuildingFrame`), *Cancel all orders on map* (cancelable designations + `Blueprint` + `BuildingFrame`) |

- **Context Badge & Watermark**: `DesignatorBadgeRenderer` draws `Badges/RightClickOverlay.png` (`14x14` rendered from `16x16` texture) on designator buttons with >= 1 enabled context action when `ShowContextMenuBadge` is `true`. `FloatMenuPatches` renders `Badges/ContextMenuWatermark.png` (`32x32` at `0.45f` alpha) in context `FloatMenu`s when `ShowContextMenuWatermark` is `true`.
- **Extended Context Action Hotkey (`=`)**: When `ExtendedContextHotkey` is `true`, no designator is selected, and >= 1 object is selected, pressing `=` evaluates priority order: *Mine connected ores* -> *Cancel all of this type* -> *Select similar*.
- **Shared Hotkey Preservation**: `TimeControlsPatches` + `TimeControlsHotkeyPreserver` detects active AllowTool `KeyDown` events before `TimeControls.DoTimeControlsGUI` runs and restores `EventType.KeyDown` if `TimeControls` consumes the event into `EventType.Used`.
- **Shift-Click Tool Pickup**: When `EnableShiftClickToolPickup` is `true`, holding `Shift` and clicking a Reverse Designator Gizmo equips the matching Orders `Designator` via `ToolRegistry.FindOrdersDesignator` onto the cursor instead of immediately executing it on the selection.

---

## 5. KeyBindings, Defs & Settings Specification

### 5.1 KeyBindings (`KeyBindingCategoryDef`: `AllowTool`)

| DefName | Default Key | Behavior |
| --- | --- | --- |
| `AllowTool_DesignatorAllow` | `Z` | Select `Designator_Allow` |
| `AllowTool_DesignatorForbid` | `End` | Select `Designator_Forbid` |
| `AllowTool_DesignatorAllowAll` | `Home` | Trigger `Designator_AllowAll` |
| `AllowTool_DesignatorSelectSimilar` | `P` | Select `Designator_SelectSimilar` |
| `AllowTool_DesignatorHaulUrgently` | `O` | Select `Designator_HaulUrgently` |
| `AllowTool_DesignatorFinishOff` | `None` | Select `Designator_FinishOff` |
| `AllowTool_DesignatorHarvestFullyGrown` | `None` | Select `Designator_HarvestFullyGrown` |
| `AllowTool_DesignatorStripMine` | `None` | Select `Designator_StripMine` |
| `AllowTool_ToolContextMenuAction` | `Equals` | Execute primary context action |

### 5.2 Mod Settings (`AllowToolSettings : Verse.ModSettings` / `AllowToolSettingsData`)

Exposed via `AllowToolMod.DoSettingsWindowContents(Rect inRect)` delegating to `AllowToolSettingsWindowRenderer` with numeric fields (`TextFieldNumericLabeled`), collapsible toggle sections, and a `"Reset all settings to defaults"` button. Toggle sets are serialized as **disabled-ID negative lists** so newly added tools/providers/reverse designators default to enabled:

| Scribe Key | Property (`AllowToolSettingsData`) | Type | Default | Description |
| --- | --- | --- | --- | --- |
| `useGlobalHotkeys` | `UseGlobalHotkeys` | `bool` | `true` | Allow tool hotkeys outside Architect Orders tab |
| `selectionLimit` | `SelectionLimit` | `int` | `80` | Max things selected by Select Similar (`10..500`) |
| `showContextMenuBadge` | `ShowContextMenuBadge` | `bool` | `true` | Show small mouse icon on extended tools |
| `showContextMenuWatermark` | `ShowContextMenuWatermark` | `bool` | `false` | Show watermark inside context FloatMenus |
| `extendedContextHotkey` | `ExtendedContextHotkey` | `bool` | `true` | Allow `=` hotkey when items selected and no tool active |
| `enableShiftClickToolPickup` | `EnableShiftClickToolPickup` | `bool` | `true` | Shift-click reverse designator picks up tool |
| `replaceForbidAllowIcons` | `ReplaceForbidAllowIcons` | `bool` | `true` | Use clean-room Allow/Forbid icons |
| `showHaulPlusWorkType` | `ShowHaulPlusWorkType` | `bool` | `true` | Show `Haul+` column in Work tab |
| `storageSpaceAlert` | `StorageSpaceAlert` | `bool` | `true` | Show No Storage Space alert for Haul Urgently |
| `showFinishOffWorkType` | `ShowFinishOffWorkType` | `bool` | `false` | Show `Finish` column in Work tab |
| `finishOffMinMeleeSkill` | `FinishOffMinMeleeSkill` | `int` | `5` | Required Melee skill for Finish Off (`0..20`) |
| `finishOffUnforbidsDrops` | `FinishOffUnforbidsDrops` | `bool` | `true` | Auto-unforbid corpses/drops from Finish Off |
| `enableDraftedHunt` | `EnableDraftedHunt` | `bool` | `true` | Show Drafted Hunt toggle on drafted colonists |
| `draftedHuntFinishDowned` | `DraftedHuntFinishDowned` | `bool` | `true` | Drafted Hunt finishes off downed prey |
| `draftedHuntDesignatedOnly` | `DraftedHuntDesignatedOnly` | `bool` | `false` | Drafted Hunt targets Hunt-designated animals only |
| `draftedHuntUnforbidPrey` | `DraftedHuntUnforbidPrey` | `bool` | `true` | Drafted Hunt unforbids killed prey |
| `stripMineHorizontalSpacing` | `StripMineHorizontalSpacing` | `int` | `3` | Strip Mine horizontal pitch (`2..10`) |
| `stripMineVerticalSpacing` | `StripMineVerticalSpacing` | `int` | `3` | Strip Mine vertical pitch (`2..10`) |
| `stripMineShowWindow` | `StripMineShowWindow` | `bool` | `true` | Show Strip Mine dialog on tool pickup |
| `stripMineVariableOffset` | `StripMineVariableOffset` | `bool` | `true` | Anchor Strip Mine grid to drag origin |
| `maxConnectedMineCells` | `MaxConnectedMineCellsLimit` | `int` | `500` | Safety cap for Mine Connected BFS (`50..2000`) |
| `disabledTools` | `DisabledTools` | `HashSet<string>` | Empty (all enabled) | Disabled custom tool IDs |
| `disabledContextProviders` | `DisabledContextProviders` | `HashSet<string>` | Empty (all enabled) | Disabled context menu provider IDs |
| `disabledReverseDesignators` | `DisabledReverseDesignators` | `HashSet<string>` | Empty (all enabled) | Disabled reverse designator IDs |

---

## 6. Newly Generated Asset Inventory (`CON-03`)

All textures are newly generated PNGs with zero copied files from `761421485`:

| Asset Path (`Textures/AllowTool/UI/...` or `About/...`) | Dimensions | Purpose |
| --- | --- | --- |
| `About/Preview.png` | Preview | Mod preview banner |
| `Designators/Allow.png`, `AllowHighlight.png` | `64x64` | Allow designator button & drag tile highlight |
| `Designators/Forbid.png`, `ForbidHighlight.png` | `64x64` | Forbid designator button & drag tile highlight |
| `Designators/AllowAll.png` | `64x64` | Allow Everything command icon |
| `Designators/SelectSimilar.png`, `SelectSimilarHighlight.png` | `64x64` | Select Similar button & drag tile highlight |
| `Designators/HaulUrgently.png`, `HaulUrgentlyHighlight.png` | `64x64` | Haul Urgently button & drag tile highlight |
| `Designators/FinishOff.png`, `FinishOffHighlight.png` | `64x64` | Finish Off button & drag tile highlight |
| `Designators/HarvestFullyGrown.png`, `HarvestFullyGrownHighlight.png` | `64x64` | Harvest Fully Grown button & highlight |
| `Designators/StripMine.png`, `StripMineHighlight.png` | `64x64` | Strip Mine button & drag grid highlight |
| `Designations/HaulUrgentlyOverlay.png` | `64x64` | World map overlay on urgent-haul items |
| `Designations/FinishOffOverlay.png` | `64x64` | World map overlay on finish-off pawns |
| `Gizmos/DraftedHunt.png` | `64x64` | Drafted Hunt `Command_Toggle` icon |
| `Motes/WeaponGlint.png` | `64x64` | `MoteWeaponGlint` graphic for Finish Off |
| `Badges/RightClickOverlay.png` | `16x16` | Corner mouse badge on extended designators |
| `Badges/ContextMenuWatermark.png` | `32x32` | Optional FloatMenu watermark |
| `Badges/ModIcon.png` | `32x32` | Mod list icon (`About.xml` `modIconPath`) |

**Sounds**: Zero custom audio files. Reuses vanilla RimWorld `SoundDefOf` definitions (`Tick_High`, `Tick_Low`, `ThingSelected`, `Click`, `Designate_Haul`, `Designate_Slaughter`, `Designate_HarvestPlants`, `Designate_HarvestWood`, `Designate_CutPlants`, `Designate_Hunt`, `Designate_Mine`, `Designate_Claim`, `Designate_Cancel`, `Designate_Failed`, `Designate_DragStandard`, `Designate_DragStandard_Changed`, `MeleeHit_Metal_Sharp`, `Checkbox_TurnedOn`, `Checkbox_TurnedOff`).

---

## 7. Non-Functional Requirements

| ID | Category | Requirement |
| --- | --- | --- |
| `NFR-01` | **Thread Safety** | `TypedActionRegistry<TAction>` uses `ConcurrentDictionary` + `ImmutableArray`. `AllowToolSettingsData` protects scalar settings with `volatile` and disabled-ID sets with a private lock plus snapshot/replace methods. `DraftedHuntTracker` synchronizes access with a private lock; `DraftedHuntEvaluator` uses `[ThreadStatic]` reusable buffers. `SacredPlantFilter` and `PickUpAndHaulBridge` use double-checked locking; `ContextActionProviders.RegisterAll` uses `Interlocked.Exchange`; `AllowToolMod._instance` is `volatile`; `ConditionalWeakTable` tagging uses `AddOrUpdate`. |
| `NFR-02` | **Time & Space Complexity** | `WorkGiver_HaulUrgently` and `WorkGiver_FinishOff` operate in $O(D)$ over active designations. `ConnectedClusterFinder` uses iterative BFS capped at `maxCells` ($O(\min(V, \text{maxCells}))$). `SelectionMatcher.SelectMatching` runs in $O(M)$ when not truncating and $O(M \log K)$ time / $O(K)$ space via a bounded max-heap when truncating to $K$. `DraftedHuntEvaluator` prunes stale tracker IDs in $O(C + H)$ and collects candidate prey once per map tick ($O(D)$ when `DraftedHuntDesignatedOnly` is enabled). `MapTargetQuery` leverages RimWorld `ThingRequestGroup` buckets for plants, haulables, corpses, blueprints, and building frames. |
| `NFR-03` | **Allocation Hygiene** | Zero per-tick heap allocations in `AllowToolMapComponent.MapComponentTick` when no pawns have Drafted Hunt enabled; reusable thread-local/instance buffers in `DraftedHuntEvaluator` and `AllowToolMapComponent`; lazy iterator append in `PawnPatches.GetGizmos_Postfix`; zero-allocation `Designator_SelectSimilar.HasSelectedTemplate()` and single-per-frame template `HashSet` construction in `Designator_SelectSimilar.CreateHighlightCellPredicate()`. |
| `NFR-04` | **Localization** | All UI strings MUST be keyed in `Languages/English/Keyed/AllowTool_Keyed.xml`. |

---

## 8. Testing, Verification & CI Plan

### 8.1 Unit Tests (`AllowTool.Tests`)

Pure C# logic in `AllowTool.Logic` is verified via xUnit (`dotnet test AllowTool.Tests/AllowTool.Tests.csproj`) without Unity/RimWorld runtime dependencies:

- `AllowToolSettingsDataTests`: Default specification values, clamping bounds, toggle sets, snapshot/replace APIs, null/empty guards, and multi-threaded concurrent read/write stress tests.
- `ConnectedClusterFinderTests`: 4-way vs 8-way flood-fill, cycle avoidance without duplicates, `maxCells` cap, zero-cap behavior, null argument validation, and `GridCoord` equality/formatting.
- `SelectionMatcherTests`: `ThingDef`/`Stuff` & multi-template matching, closest-first bounded max-heap truncation (including large 2000-candidate pools), deterministic input-order tie-breaking for equal distances, exact-limit non-truncation, `Alt` bypass, empty/zero-limit handling, and null argument validation.
- `StripMinePatternCalculatorTests`: Spacing clamping (`2..10`), variable drag-origin offset vs fixed world-origin offset, and negative coordinate positive-modulo wrapping.
- `TimeControlsHotkeyPreserverTests`: Non-KeyDown short-circuiting, active vs inactive hotkey preservation, null predicate validation, and `ShouldRestoreKeyDown` truth table.
- `TypedActionRegistryTests`: Multi-threaded concurrent registration and read stress tests, unknown/null type lookups.
- `UrgentHaulJobSelectorTests`: Strict synchronization between `HasJob` and `CreateJob` across storage-only, bridge-only, both-available, neither-available, and precondition-failure paths, probe job release verification, and null callback validation.

### 8.2 CI Configuration

- [.github/workflows/test.yml](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/.github/workflows/test.yml) restores `AllowTool.slnx`, builds in `Debug`, and executes `dotnet test --project AllowTool.Tests/AllowTool.Tests.csproj --no-restore -c Debug` on pushes and pull requests to `master`.

### 8.3 In-Game Verification (RimWorld 1.7)

1. Load RimWorld 1.7 with Core + Harmony + AllowTool only (confirm zero HugsLib dependency and clean log).
2. Verify all 8 `Orders` designators replace vanilla Forbid/Unforbid cleanly in the expected order with newly generated icons.
3. Verify all 14 context menu providers, mouse badges, optional watermark, `=` Context Action hotkey (including extended mode on selected items), shared `Home` hotkey preservation with `TimeControls`, and Shift-click reverse designator tool pickup.
4. Verify `Haul+` and `Finish` WorkType visibility toggles, `Alert_UrgentHaulNoStorage`, `Finish Off` skill/friendly/reach guards + vanilla sound glint, `HarvestFullyGrown` sacred tree protection, `StripMine` dialog + live preview, and `Drafted Hunt` gizmo + right-click options + prey auto-unforbid.

---

## 9. Requirements Traceability Matrix

| Requirement (`requirements.md`) | Spec Section(s) |
| --- | --- |
| Clean-room re-implementation for RimWorld 1.7+ | §1, §2.1, §3, §4 |
| Different, modern architecture from legacy (`761421485`) | §2.2 (`CON-02`, `CON-04`, `CON-05`), §2.3, §3.3, §7 |
| No HugsLib (`818773962`) dependency; Harmony only | §2.2 (`CON-01`), §2.3, §3.1, §5.2 |
| Newly generated icons & zero copied textures/sounds | §2.2 (`CON-03`), §6 |
| Vanilla sounds reuse | §2.3, §4.4, §6 |
| Sacred tree protection, shared hotkey preservation, PUAH soft interop | §2.1, §4.3, §4.5, §4.8 |
| Automated unit testing of pure logic | §3.1, §3.3, §8.1, §8.2 |
