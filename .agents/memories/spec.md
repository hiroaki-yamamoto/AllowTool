---
id: spec
title: AllowTool Clean-Room Technical Specification
content: Complete clean-room functional, architectural, asset, and verification specification for AllowTool (RimWorld 1.7+), derived from analysis of legacy mod 761421485 without HugsLib or copied assets
---

# AllowTool Clean-Room Specification

## 1. Document Metadata & Protocol Conformance

| Field | Value |
| --- | --- |
| Document ID | `spec` |
| Source Requirements | [requirements.md](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/.agents/memories/requirements.md) |
| Reference Baseline | Legacy AllowTool (`UnlimitedHugs.AllowTool` v3.14.0, Workshop ID `761421485`) |
| Target Platform | RimWorld 1.7+ (`Krafs.Rimworld.Ref` `1.7.5031-unstable`) |
| Runtime / SDK | `.NET 10.0` (`net10.0`), `Lib.Harmony` `3.0.0-rc.10` |
| Status | Ready for Implementation |

### 1.1 Normative Keywords

The keywords **MUST**, **MUST NOT**, **SHOULD**, **SHOULD NOT**, and **MAY** in this specification are to be interpreted as normative requirements for implementation and verification.

---

## 2. Scope, Constraints & Architectural Differentiation

### 2.1 Functional Scope

Achieve 100% functional parity with legacy AllowTool (`761421485`) for RimWorld 1.7+ using an independent clean-room design:

- **8 Custom Architect Orders Designators** (replacing vanilla `Designator_Forbid` and `Designator_Unforbid`): `Allow`, `Forbid`, `AllowAll`, `SelectSimilar`, `HaulUrgently`, `FinishOff`, `HarvestFullyGrown`, and `StripMine`
- **4 Reverse Designators** (selected-thing command Gizmos): `SelectSimilar`, `HaulUrgently`, `FinishOff`, `HarvestFullyGrown`
- **Designator Context Menu Framework**: Right-click `FloatMenu` actions on both custom and vanilla `Orders` designators (`Mine`, `Haul`, `Strip`, `Harvest`, `HarvestWood`, `Cut`, `Hunt`, `Cancel`), optional mouse badge overlay, optional menu watermark, `Context Action` (`=`) hotkey (including extended mode when items are selected), and Shift-click tool pickup
- **2 WorkTypes & WorkGivers**: `HaulingUrgent` (`Haul+`) and `FinishingOff` (`Finish`), plus `JobDriver_FinishOff` and custom right-click `FloatMenu` execution option
- **Drafted Hunt (`PartyHunt`)**: Drafted-colonist toggle Gizmo with right-click settings menu and automated wildlife targeting
- **Strip Mine Configuration Window**: Interactive grid spacing/offset configuration dialog with auto-apply mode
- **Storage Space Alert**: Notification alert when `HaulUrgently` items have no reachable valid storage
- **Loading Tips & Localization**: `TipSetDef` tips and keyed translation strings
- **Native Mod Settings & KeyBindings**: Full per-tool, per-context-provider, per-reverse-designator, and behavioral configuration

### 2.2 Hard Constraints

| ID | Constraint | Source |
| --- | --- | --- |
| `CON-01` | **No HugsLib Dependency**: Including HugsLib (`818773962`) as a dependency, package reference, or XML `UpdateFeatureDef` is strictly **prohibited**. All mod bootstrapping, settings persistence, UI, and ticking MUST use native RimWorld APIs (`Verse.Mod`, `Verse.ModSettings`, `GameComponent`, `MapComponent`) and `Lib.Harmony`. | `requirements.md` |
| `CON-02` | **Clean-Room Implementation**: Source code MUST NOT be copied or decompiled into the implementation. Behavior MUST be realized via a distinct, modern architecture. | `requirements.md` |
| `CON-03` | **No Copied Resources**: Copying textures or audio files from the legacy mod is strictly **prohibited**. All PNG textures MUST be newly generated; all audio MUST reuse existing vanilla RimWorld `SoundDef`s (zero `.wav`/`.ogg` files shipped). | `requirements.md` |
| `CON-04` | **Minimize Reflection**: Avoid runtime reflection (`Activator.CreateInstance`, assembly scanning, `AccessTools` field reflection where public APIs exist). Prefer compile-time typed registries and `[DefOf]` bindings (`refactoring/SKILL.md`). | Skill Rules |
| `CON-05` | **Thread-Safe & Complexity-Bounded**: Shared registries and caches MUST be thread-safe (`ConcurrentDictionary`, immutable snapshots, or explicit locks). Avoid $O(W \times H)$ full-map scans in tick/WorkGiver paths (`general/SKILL.md`). | Skill Rules |

### 2.3 Clean-Room Architectural Differences from Legacy

| Subsystem | Legacy Approach (`761421485`) | Clean-Room Approach (This Spec) |
| --- | --- | --- |
| Mod Lifecycle & Settings | HugsLib `ModBase`, `ModSettingsPack`, `UpdateFeatureDef` (`News/`) | Native `Verse.Mod` + `Verse.ModSettings` (`ExposeData` / `DoSettingsWindowContents`), `MapComponent`, and `GameComponent`; zero update-news bloat |
| Designator Defs | Custom `AllowTool.ThingDesignatorDef` & `AllowTool.ReverseDesignatorDef` XML schemas instantiated via reflection | Standard `Designator` subclasses registered via strongly-typed compile-time `ToolDescriptor` / `ToolRegistry`; reverse designators injected cleanly via `ReverseDesignatorDatabase` |
| Orders Menu Patching | Fragile positional `xpath` (`li[13]`) in `Patches/AllowToolDesignators.xml` | Anchored XML patch relative to `Designator_Unforbid` / `Designator_Claim` (by `text()`, never hardcoded index) before removing vanilla `Designator_Forbid` and `Designator_Unforbid` |
| Context Action Discovery | Reflection-based provider discovery & HugsLib hook dispatch | Explicit `ConcurrentDictionary<Type, ContextActionGroup>` registry initialized at startup with shared `MapTargetQuery` scope helpers |
| WorkType Visibility | Static XML `<visible>` flag requiring full game restart | Dynamic runtime `WorkTypeDef.visible` update + `MainTabWindow_Work` column refresh on settings change (with fallback note for third-party WorkTab caches) |
| Audio FX | Custom `Sounds/metalGlint.wav` + `AllowToolMetalGlint` `SoundDef` | Vanilla `SoundDefOf` reuse (e.g., `MeleeHit_Metal_Sharp` / `Tick_High` / `Tick_Low` / `ThingSelected`) inside `EffecterDef` and designators |
| Texture Organization | Flat `Textures/*.png` root namespace | Scoped `Textures/AllowTool/UI/...` hierarchy with newly generated vector/procedural PNGs |

---

## 3. System Architecture & Mod Layout

### 3.1 Project & Dependency Configuration

- **Project**: [AllowTool.csproj](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/AllowTool/AllowTool.csproj) (`net10.0`, `Nullable=enable`, `ImplicitUsings=enable`)
- **Packages**: `Krafs.Rimworld.Ref` (`1.7.5031-unstable`), `Lib.Harmony` (`3.0.0-rc.10`)
- **`About/About.xml`**:
  - `packageId`: `AllowTool.CleanRoom` (or compatible clean identifier; never claim `UnlimitedHugs.HugsLib` dependency)
  - `supportedVersions`: `<li>1.7</li>`
  - `modDependencies`: `brrainz.harmony` only
  - `loadAfter`: `Ludeon.RimWorld`, `brrainz.harmony`

### 3.2 RimWorld Mod Directory Layout

```text
AllowTool/
├── About/
│   ├── About.xml
│   └── Preview.png                  # Newly generated preview image
├── LoadFolders.xml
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
| `AllowTool.Core` | `AllowToolMod` (`Verse.Mod`), `AllowToolSettings` (`Verse.ModSettings`), `AllowToolDefOf` (`[DefOf]`), `ToolRegistry` (compile-time metadata & enable/disable state), `AllowToolMapComponent` (per-map state & clean-up), `SacredPlantFilter` (protects Anima, Gauranlen, Polux, Harbinger trees). |
| `AllowTool.Designators` | `Designator_Allow`, `Designator_Forbid`, `Designator_AllowAll`, `Designator_SelectSimilar`, `Designator_HaulUrgently`, `Designator_FinishOff`, `Designator_HarvestFullyGrown`, `Designator_StripMine`, plus `StripMinePatternCalculator` (pure math) and `Window_StripMine` (tool settings dialog). |
| `AllowTool.Context` | `ContextActionRegistry` (`ConcurrentDictionary<Type, IReadOnlyList<ContextAction>>`), `ContextActionExecutor`, `ReverseDesignatorInjector`, `GlobalHotkeyHandler`, `DesignatorBadgeRenderer`. |
| `AllowTool.Work` | `WorkGiver_HaulUrgently`, `WorkGiver_FinishOff`, `JobDriver_FinishOff`, `Alert_UrgentHaulNoStorage`, `PickUpAndHaulBridge` (optional soft mod interop, zero hard dependency). |
| `AllowTool.Combat` | `DraftedHuntTracker` (per-map `HashSet<int>` of enabled pawn `thingIDNumber`s persisted via `Scribe`), `DraftedHuntEvaluator` (range/LOS/filter acquisition), `DraftedHuntGizmoProvider`. |
| `AllowTool.Patches` | Minimal Harmony patches targeting `Designator` GUI/right-click, `ReverseDesignatorDatabase`, `Pawn.GetGizmos`, `FloatMenuMakerMap` (Finish Off direct option), `UIRootOnGUI` (global hotkeys), and `WorkTypeDef` visibility. |

---

## 4. Functional Specifications

### 4.1 Allow, Forbid & Allow Everything (`FR-ALLOW`)

| ID | Behavior Specification |
| --- | --- |
| `FR-ALLOW-01` | **`Designator_Allow` (`Z` key)**: Drag-designates all un-fogged things with `CompForbiddable` in the dragged rect whose `Forbidden == true`, setting `Forbidden = false`. Plays `SoundDefOf.Tick_High`. Reports count (`Allow_area_success` / `Allow_area_failure`). |
| `FR-ALLOW-02` | **`Designator_Forbid` (`End` key)**: Drag-designates all un-fogged forbiddable things in the dragged rect whose `Forbidden == false`, setting `Forbidden = true`. Plays `SoundDefOf.Tick_Low`. Reports count (`Forbid_area_success` / `Forbid_area_failure`). |
| `FR-ALLOW-03` | **`Designator_Allow` / `Designator_Forbid` Context Actions**: Right-clicking (or pressing `ContextAction`) offers **Allow all visible things** / **Forbid all visible things**, operating over `Find.CameraDriver.CurrentViewRect` intersected with `Map` bounds. |
| `FR-ALLOW-04` | **`Designator_AllowAll` (`Home` key)**: Instant non-drag command (executes on `ProcessInput`) that unforbids all un-fogged forbidden things across the active map. Default excludes buildings and skeletons/non-fresh corpses. **Modifiers**: Holding `Ctrl`/`Command` includes buildings; holding `Shift` includes skeletons and rotting/non-fresh corpses. |
| `FR-ALLOW-05` | **Icon Replacement Toggle**: `AllowToolSettings.replaceForbidAllowIcons` controls whether `Designator_Allow` and `Designator_Forbid` render the newly generated high-contrast clean-room icons or vanilla `TexCommand` / vanilla forbid-allow icons. |

### 4.2 Select Similar (`FR-SELECT`)

| ID | Behavior Specification |
| --- | --- |
| `FR-SELECT-01` | **Two-Phase & Pre-Selected Modes**: If `Find.Selector.SelectedObjects` has >= 1 eligible `Thing`, dragging selects only un-fogged Things matching any template's `ThingDef` (and `Stuff` when `Stuff != null`). If nothing is selected, cursor displays `SelectSimilar_cursor_needConstraint` and clicking picks an initial template Thing before dragging. |
| `FR-SELECT-02` | **Modifier Keys**: Holding `Shift` preserves/appends to the existing selection (or picks additional templates); holding `Alt` bypasses `AllowToolSettings.selectionLimit`. |
| `FR-SELECT-03` | **Bounded Selection & Closest-First Truncation**: Enforce `AllowToolSettings.selectionLimit` (default `80`, slider `10..500`). When candidates exceed the limit (and `Alt` is not held), sort candidates by squared distance to camera/anchor center and select the closest $K$ items, displaying `Designator_context_similar_*_part` feedback. |
| `FR-SELECT-04` | **Context Menu Scopes**: Right-clicking `Designator_SelectSimilar` provides: *Select similar things on map*, *Select similar things in visible area*, and *Select similar things in home area*. |
| `FR-SELECT-05` | **Reverse Designator**: When valid Things are selected, display a *Select similar* Gizmo (`ReverseSelectSimilar`) that activates `Designator_SelectSimilar` pre-constrained to the selection. |

### 4.3 Haul Urgently & `Haul+` (`FR-HAUL`)

| ID | Behavior Specification |
| --- | --- |
| `FR-HAUL-01` | **`Designator_HaulUrgently` (`O` key)**: Dragging or clicking marks un-fogged haulable Things (`thing.def.EverHaulable && thing.Spawned` and not already in a valid highest-needed storage cell or already designated) with `HaulUrgentlyDesignation`. Automatically unforbids designated items (`ForbidUtility.SetForbidden(thing, false)`). |
| `FR-HAUL-02` | **Shift-Interrupt Modifier**: Holding `Shift` while designating `HaulUrgently` interrupts eligible colonists' lower-priority jobs (`EndCurrentJob(JobCondition.InterruptForced)`) so urgent haulers respond immediately. |
| `FR-HAUL-03` | **`HaulingUrgent` (`Haul+`) WorkType & `WorkGiver_HaulUrgently`**: Define `WorkTypeDef` (`defName: HaulingUrgent`, `labelShort: Haul+`, `naturalPriority: 1180`, `workTags: ManualDumb, Hauling, AllWork`). `WorkGiver_HaulUrgently` scans ONLY `map.designationManager.SpawnedDesignationsOfDef(AllowToolDefOf.HaulUrgentlyDesignation)` ($O(D)$ complexity) and creates standard haul jobs via `HaulAIUtility.HaulToStorageJob` (with optional soft-interop hook if *Pick Up And Haul* is active). |
| `FR-HAUL-04` | **Designation Lifecycle Cleanup**: Remove `HaulUrgentlyDesignation` automatically when the item is hauled into a valid matching storage cell, equipped/consumed, or despawned. |
| `FR-HAUL-05` | **Context Actions & Reverse Designator**: Right-clicking offers *Haul visible items urgently* and *Haul all map items urgently*. Reverse designator shows on selected haulable items. |
| `FR-HAUL-06` | **`Alert_UrgentHaulNoStorage`**: When `AllowToolSettings.storageSpaceAlert` is `true`, display a RimWorld `Alert` (`AlertPriority.Medium`) whenever spawned `HaulUrgentlyDesignation` items exist that lack any valid reachable storage cell (`!StoreUtility.TryFindBestBetterStoreCellFor(...)`), listing affected item labels. |

### 4.4 Finish Off (`FR-FINISH`)

| ID | Behavior Specification |
| --- | --- |
| `FR-FINISH-01` | **`Designator_FinishOff` & Reverse Designator**: Marks downed living pawns (`pawn.Downed && !pawn.Dead`) with `FinishOffDesignation`. Default excludes player colonists, allies, and non-hostile/tame colony pawns. Holding `Shift` includes colonists and allies. Reverse designator appears on selected downed pawns. |
| `FR-FINISH-02` | **Melee Skill & Capability Rules**: Requires a colonist not incapable of `WorkTags.Violent` whose `Melee` skill level is `>= AllowToolSettings.finishOffMinMeleeSkill` (default `5`, range `0..20`). |
| `FR-FINISH-03` | **`FinishingOff` WorkType & Direct Right-Click Menu**: `WorkTypeDef` (`defName: FinishingOff`, `labelShort: Finish`, `naturalPriority: 1140`, `<visible>false</visible>` by default, toggleable via `showFinishOffWorkType`). `WorkGiver_FinishOff` (`directOrderable: false`) plus a clean Harmony postfix on `FloatMenuMakerMap` adds `"Finish off {0}"` to drafted/undrafted colonist right-click menus—disabled with reason `"melee skill {0} required"` or `"friendly, hold Shift"` when blocked. |
| `FR-FINISH-04` | **`JobDriver_FinishOff` & FX**: Pawn walks adjacent (`PathEndMode.Touch`), pauses briefly for swing windup, triggers `EffecterWeaponGlint` (`MoteWeaponGlint` + vanilla metallic/melee `SoundDef`, e.g. `SoundDefOf.MeleeHit_Metal_Sharp`), kills the target cleanly (`DamageInfo` execution / `pawn.Kill`), and clears the designation. If `AllowToolSettings.finishOffUnforbids` is `true`, automatically unforbids the resulting corpse and dropped items/gear. |
| `FR-FINISH-05` | **Context Action**: Right-clicking `Designator_FinishOff` offers *Finish off all downed creatures* (respecting `Shift` for allies). |

### 4.5 Harvest Fully Grown & Sacred Plant Protection (`FR-HARVEST`)

| ID | Behavior Specification |
| --- | --- |
| `FR-HARVEST-01` | **`Designator_HarvestFullyGrown`**: Marks mature harvestable plants (`plant.HarvestableNow && plant.LifeStage == PlantLifeStage.Mature` and `plant.Growth >= 0.999f` or crop/tree yield-ready threshold) with `DesignationDefOf.HarvestPlant`. **Modifiers**: `Shift` includes non-tree plants only; `Ctrl`/`Command` includes trees only. |
| `FR-HARVEST-02` | **Sacred / Special Plant Protection**: Automated bulk/drag tools (`HarvestFullyGrown`, plus context actions on `Harvest`, `HarvestWood`, `Cut`) MUST exclude sacred/special trees (Anima tree, Gauranlen tree, Polux tree, Harbinger tree, or any `Plant` whose `def` has ritual/special link properties such as `Plant.def.plant.isGauranlenTree` / `ThingDefOf.Plant_TreeAnima` / `Plant_TreePolux` / `Plant_TreeHarbinger`). |
| `FR-HARVEST-03` | **Context Actions & Reverse Designator**: Right-clicking offers *Harvest fully grown plants on map* and *Harvest fully grown plants in home area*. Reverse designator appears on selected mature plants/trees. |

### 4.6 Strip Mine (`FR-STRIP`)

| ID | Behavior Specification |
| --- | --- |
| `FR-STRIP-01` | **`Designator_StripMine` & `StripMinePatternCalculator`**: Dragging a rectangle computes a grid/cross-shaft mine pattern over mineable, un-fogged buildings (`building.def.mineable`) and applies `DesignationDefOf.Mine`. |
| `FR-STRIP-02` | **Grid Math**: Given cell $(x, z)$, spacing $(S_x, S_z)$ (where spacing = pillar width + 1, default pitch `3` or `4` configurable `2..10`), and origin $(x_0, z_0)$ (`dragStartCell` when `variableOffset == true`, or $(0, 0)$ when `variableOffset == false`): cell is designated iff $((x - x_0) \bmod S_x == 0) \lor ((z - z_0) \bmod S_z == 0)$ (with `((v % s) + s) % s` positive modulo for negative deltas). |
| `FR-STRIP-03` | **`Window_StripMine` Configuration Dialog**: Shown automatically on tool activation when `stripMineShowWindow == true` (or when holding `Shift` if `stripMineShowWindow == false`). Provides `Horizontal spacing`, `Vertical spacing`, `Show this window` toggle, and `Variable grid offset` toggle. Live drag preview renders highlights only on cells matching `StripMinePatternCalculator`. |

### 4.7 Drafted Hunt (`FR-DHUNT`)

| ID | Behavior Specification |
| --- | --- |
| `FR-DHUNT-01` | **Toggle Gizmo & Right-Click Menu**: When `AllowToolSettings.enableDraftedHunt` is `true`, drafted player colonists display a `Command_Toggle` Gizmo (*Drafted hunt*). Right-clicking the Gizmo opens a `FloatMenu` directly toggling `draftedHuntFinishDowned`, `draftedHuntDesignatedOnly`, and `draftedHuntUnforbidPrey`. |
| `FR-DHUNT-02` | **Target Acquisition**: `AllowToolMapComponent` / `DraftedHuntEvaluator` runs at a throttled cadence (every `15` ticks) for enabled drafted pawns that are idle (`!pawn.pather.Moving && pawn.CurJobDef == JobDefOf.Wait_Combat` and no explicit player attack order). Acquires the nearest valid wild animal within equipped weapon range and line-of-sight (`GenSight.LineOfSight`), excluding colony/allied/bonded animals, non-huntable entities, and (when `draftedHuntDesignatedOnly == true`) animals lacking `DesignationDefOf.Hunt`. |
| `FR-DHUNT-03` | **Downed Finishing & Auto-Unforbid**: When `draftedHuntFinishDowned == true`, drafted hunters can shoot/finish downed wild prey. When `draftedHuntUnforbidPrey == true`, animals killed by a Drafted Hunt pawn have their corpses automatically unforbidden. |

### 4.8 Vanilla Designator Context Actions & Extended Hotkeys (`FR-EXT`)

| Vanilla / Custom Designator | Context Menu Actions |
| --- | --- |
| `Designator_Mine` | *Mine connected ores* (iterative BFS from already-designated `DesignationDefOf.Mine` ore tiles over matching `ThingDef` up to `maxConnectedMineCells`), *Select "Strip mine" tool* |
| `Designator_Haul` | *Haul everything* |
| `Designator_Strip` | *Strip all enemies* (downed/dead hostile pawns with apparel/equipment) |
| `Designator_PlantsHarvest` | *Harvest all plants*, *Harvest plants in home area* (respecting sacred tree filter) |
| `Designator_PlantsHarvestWood` | *Chop all wood*, *Chop all wood in home area* (respecting sacred tree filter) |
| `Designator_PlantsCut` | *Cut all blighted plants* (checks `plant.Blighted`, respecting sacred tree filter) |
| `Designator_Hunt` | *Hunt all animals* |
| `Designator_Cancel` | *Cancel all building blueprints*, *Cancel all orders on map* (things + terrain), *Cancel all of this type* (cancels all designations matching those on currently selected items) |

- **Context Badge & Watermark**: Draw `Badges/RightClickOverlay.png` (`16x16`) on designator buttons with >= 1 enabled context action when `showContextMenuBadge` is `true`. Optionally render `Badges/ContextMenuWatermark.png` (`32x32`) in context `FloatMenu` when `showContextMenuWatermark` is `true`.
- **Extended Context Action Hotkey (`=`)**: When `extendedContextHotkey` is `true`, no designator is selected, and >= 1 Thing is selected, pressing `=` invokes the primary context action of the first applicable visible tool (e.g., *Mine connected ores* on a selected ore tile, or *Cancel all of this type* / *Select similar*).
- **Shift-Click Tool Pickup**: When `enableShiftClickToolPickup` is `true`, holding `Shift` and clicking a Reverse Designator Gizmo on selected items picks up that Architect `Designator` onto the cursor instead of immediately executing it on the selection.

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

### 5.2 Mod Settings (`AllowToolSettings : Verse.ModSettings`)

Exposed via `AllowToolMod.DoSettingsWindowContents(Rect inRect)` with collapsible sections for tool toggles, context provider toggles, and reverse designator toggles:

| Key | Type | Default | Description |
| --- | --- | --- | --- |
| `useGlobalHotkeys` | `bool` | `true` | Allow tool hotkeys outside Architect tab |
| `selectionLimit` | `int` | `80` | Max things selected by Select Similar (`10..500`) |
| `showContextMenuBadge` | `bool` | `true` | Show small mouse icon on extended tools |
| `showContextMenuWatermark` | `bool` | `false` | Show watermark inside context FloatMenus |
| `extendedContextHotkey` | `bool` | `true` | Allow `=` hotkey when items selected and no tool active |
| `enableShiftClickToolPickup` | `bool` | `true` | Shift-click reverse designator picks up tool |
| `replaceForbidAllowIcons` | `bool` | `true` | Use clean-room Allow/Forbid icons |
| `showHaulPlusWorkType` | `bool` | `true` | Show `Haul+` column in Work tab |
| `storageSpaceAlert` | `bool` | `true` | Show No Storage Space alert for Haul Urgently |
| `showFinishOffWorkType` | `bool` | `false` | Show `Finish` column in Work tab |
| `finishOffMinMeleeSkill` | `int` | `5` | Required Melee skill for Finish Off (`0..20`) |
| `finishOffUnforbidsDrops` | `bool` | `true` | Auto-unforbid corpses/drops from Finish Off |
| `enableDraftedHunt` | `bool` | `true` | Show Drafted Hunt toggle on drafted colonists |
| `draftedHuntFinishDowned` | `bool` | `true` | Drafted Hunt finishes off downed prey |
| `draftedHuntDesignatedOnly` | `bool` | `false` | Drafted Hunt targets Hunt-designated animals only |
| `draftedHuntUnforbidPrey` | `bool` | `true` | Drafted Hunt unforbids killed prey |
| `stripMineHorizontalSpacing` | `int` | `3` | Strip Mine horizontal pitch (`2..10`) |
| `stripMineVerticalSpacing` | `int` | `3` | Strip Mine vertical pitch (`2..10`) |
| `stripMineShowWindow` | `bool` | `true` | Show Strip Mine dialog on tool pickup |
| `stripMineVariableOffset` | `bool` | `true` | Anchor Strip Mine grid to drag origin |
| `maxConnectedMineCells` | `int` | `500` | Safety cap for Mine Connected BFS (`50..2000`) |
| `enabledTools` | `HashSet<string>` | All enabled | Per-tool visibility toggles |
| `enabledContextProviders` | `HashSet<string>` | All enabled | Per-context-menu provider toggles |
| `enabledReverseDesignators` | `HashSet<string>` | All enabled | Per-reverse-designator toggles |

---

## 6. Newly Generated Asset Inventory (`CON-03`)

All textures MUST be freshly created (SVG-to-PNG or original vector rendering) matching RimWorld's expected pixel dimensions, with zero copied files from `761421485`:

| Asset Path (`Textures/AllowTool/UI/...`) | Dimensions | Purpose |
| --- | --- | --- |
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

**Sounds**: Zero custom audio files. Reuse `SoundDefOf.Tick_High`, `SoundDefOf.Tick_Low`, `SoundDefOf.ThingSelected`, `SoundDefOf.Designate_Mine`, `SoundDefOf.Designate_Cancel`, `SoundDefOf.MeleeHit_Metal_Sharp`, `SoundDefOf.Checkbox_TurnedOn`, and `SoundDefOf.Checkbox_TurnedOff`.

---

## 7. Non-Functional Requirements

| ID | Category | Requirement |
| --- | --- | --- |
| `NFR-01` | **Thread Safety** | `ContextActionRegistry` and `ToolRegistry` MUST use `ConcurrentDictionary` / immutable collections. `DraftedHuntTracker` MUST isolate state per `Map` inside `AllowToolMapComponent` with explicit synchronization if accessed off the main thread. |
| `NFR-02` | **Time & Space Complexity** | `WorkGiver_HaulUrgently` MUST operate in $O(D)$ over active designations. `MineConnected` MUST use iterative BFS (`Queue<IntVec3>` + `HashSet<IntVec3>`) capped at `maxConnectedMineCells` ($O(V)$ bounded). `SelectSimilar` truncation MUST sort candidates only when exceeding `selectionLimit`. |
| `NFR-03` | **Allocation Hygiene** | No per-tick `List<T>` allocations in `AllowToolMapComponent.MapComponentTick` when no pawns have Drafted Hunt enabled; reuse pooled buffers where safe. |
| `NFR-04` | **Localization** | All UI strings MUST be keyed in `Languages/English/Keyed/AllowTool_Keyed.xml`. |

---

## 8. Testing, Verification & CI Plan

### 8.1 Unit Tests (`AllowTool.Tests`)

Extract pure C# logic into RimWorld-independent classes so `dotnet test` validates them without Unity runtime:

- `StripMinePatternCalculator`: Verify variable offset vs fixed world-grid offset, negative coordinates, and spacing bounds (`2..10`).
- `ConnectedClusterFinder` (Mine Connected BFS): Verify 4-way/8-way flood-fill, exact `ThingDef` matching, cycle avoidance, and `maxConnectedMineCells` cap.
- `SelectionMatcher`: Verify `ThingDef`/`Stuff` matching, multi-template matching, closest-first distance truncation, and `Alt` limit bypass.
- `ContextActionRegistry`: Concurrent registration/lookup stress tests.
- `AllowToolSettings`: Default initialization and value clamping invariants.

### 8.2 CI Alignment

- Update [.github/workflows/test.yml](file:///d:/SteamLibrary/steamapps/common/RimWorld/Mods/AllowTool/.github/workflows/test.yml) from `ArchoStorage.slnx` / `ArchoStorage.Tests` to `AllowTool.slnx` / `AllowTool.Tests/AllowTool.Tests.csproj` once the test project is created.

### 8.3 In-Game Verification (RimWorld 1.7)

1. Load RimWorld 1.7 with Core + Harmony + AllowTool only (confirm zero HugsLib dependency and clean log).
2. Verify all 8 `Orders` designators replace vanilla Forbid/Unforbid cleanly in the expected order with newly generated icons.
3. Verify all context menus, mouse badges, `=` Context Action hotkey (including extended mode on selected items), and Shift-click reverse designator tool pickup.
4. Verify `Haul+` and `Finish` WorkType visibility toggles, `Alert_UrgentHaulNoStorage`, `Finish Off` skill/friendly guards + vanilla sound glint, `HarvestFullyGrown` sacred tree protection, `StripMine` dialog + live preview, and `Drafted Hunt` gizmo + right-click options.

---

## 9. Requirements Traceability Matrix

| Requirement (`requirements.md`) | Spec Section(s) |
| --- | --- |
| Clean-room re-implementation for latest RimWorld | §1, §2.1, §3, §4 |
| Different approach from legacy (`761421485`) | §2.2 (`CON-02`), §2.3, §3.3 |
| No HugsLib (`818773962`) dependency | §2.2 (`CON-01`), §2.3, §3.1, §5.2 |
| Required icons & no copied textures/sounds | §2.2 (`CON-03`), §6 |
| Vanilla sounds where available | §2.3, §4.4, §6 |
