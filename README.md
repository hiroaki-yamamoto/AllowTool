# Allow Tool (Re-implemented)

[![Test](https://github.com/hiroaki-yamamoto/AllowTool/actions/workflows/test.yml/badge.svg)](https://github.com/hiroaki-yamamoto/AllowTool/actions/workflows/test.yml)

> [!NOTE]
> **AI-Assisted Development:** This mod was developed with AI assistance (as credited in [About/About.xml](About/About.xml)).

![Allow Tool Preview](About/Preview.png)

**Clean-room re-implementation of Allow Tool for RimWorld 1.7+, built natively with Harmony and without HugsLib.**

---

## Overview

Imagine a downed raider bleeding out in your killbox. You don't have the medicine or beds to spare—and honestly, even if you *did* patch them up and send them limping home, their own faction would probably accuse them of desertion in the face of the enemy. And what's the alternative? Recruiting them into *your* colony, where mandatory "recreational" Yayo quotas are practically written into the schedule and every colonist is a walking hardware store packed to the gills with questionable bionics and implants? Drop an ordinary raider into that lifestyle and they'd have a mental break before breakfast.

Sometimes, the quickest—and arguably kindest—solution is **Finish Off**.

**Allow Tool (Re-implemented)** brings that signature **Finish Off** command together with a full suite of everyday colony-management quality-of-life tools for **RimWorld 1.7+**. Built from the ground up with a clean-room architecture, native RimWorld APIs, original assets, and **Harmony** alone (no HugsLib required), it streamlines forbidding, hauling, selecting, harvesting, strip mining, and drafted hunting so you can spend less time micromanaging clicks and more time running your rimworld society.

---

## Requirements & Compatibility

| Requirement | Details |
| --- | --- |
| **RimWorld Version** | `1.7` (`supportedVersions: 1.7`) |
| **Required Dependency** | **Harmony** (`brrainz.harmony`) — [Steam Workshop](steam://url/CommunityFilePage/2009463077) / [GitHub Releases](https://github.com/pardeike/HarmonyRimWorld/releases/latest) |
| **HugsLib** | **Not required** (completely removed; zero dependency on HugsLib) |
| **Incompatible With** | Legacy **Allow Tool** (`UnlimitedHugs.AllowTool`) — do not load both together |
| **Load Order** | Load after `Ludeon.RimWorld` and `brrainz.harmony` |
| **Optional Interoperability** | **Pick Up And Haul** — when active, colonists performing **Haul+** jobs automatically use inventory-assisted hauling (`HaulToInventory`) with no extra configuration |

---

## Installation

### Standard Mod Installation

1. Install and enable **Harmony** (`brrainz.harmony`).
2. Place the `AllowTool` mod folder inside your RimWorld `Mods/` directory (or subscribe/download from your mod source).
3. In RimWorld's **Mods** menu, enable **Allow Tool (Re-implemented)** (`hyamatan.AllowTool`) **after** Core and Harmony.
4. Make sure the legacy `UnlimitedHugs.AllowTool` mod is disabled.

---

## Features

All tools appear in the **Architect → Orders** menu (replacing vanilla *Allow* and *Forbid* cleanly), and every tool, context menu provider, and reverse gizmo can be individually toggled in **Options → Mod Settings → Allow Tool**.

### 1. Allow, Forbid & Allow Everything
- **Allow (`Z`) / Forbid (`End`)**: Drag-select areas to unforbid or forbid items and buildings. Right-click either button to allow or forbid all currently visible things on screen.
- **Allow Everything (`Home`)**: Instantly unforbids all items across the active map.
  - Hold **`Ctrl` / `Cmd`** to include buildings.
  - Hold **`Shift`** to include rotting corpses and skeletons.

### 2. Select Similar (`P`)
- Selects objects matching your current selection (by item/building type and material/stuff), or click any object first to set a template and drag-select matching items.
- **Modifiers**:
  - Hold **`Shift`** to add to your existing selection.
  - Hold **`Alt`** to bypass the selection cap (default `80`, configurable `10–500`). When truncated, the closest items to your drag/camera center are prioritized.
- **Right-click actions**: Select similar things **on map**, **in visible area**, or **in home area**.

### 3. Haul Urgently & `Haul+` (`O`)
- Marks haulable items for high-priority hauling under the **`Haul+`** work column (enabled by default, prioritized above ordinary hauling) and automatically unforbids them.
- **Hold `Shift`** while designating (drag, reverse gizmo, or context menu) to immediately interrupt non-drafted `Haul+` colonists from lower-priority tasks.
- **Right-click actions**: Haul **visible items** urgently, or haul **all map items** urgently.
- **No Storage Space Alert**: Alerts you when urgently marked items have no valid reachable storage space. Urgent designations are automatically cleared once items are stored.

### 4. Finish Off
- Marks downed living creatures for swift execution via the **`Finish`** work column (disabled by default in the Work tab; enable it in Mod Settings if you want colonists to finish off targets automatically) or by right-clicking a downed target with a selected colonist.
- **Target & Safety Rules**:
  - Hostile and wild downed creatures are targeted by default; colonists, prisoners, slaves, hosted pawns, and allies are excluded unless you **hold `Shift`**.
  - Requires a violent-capable colonist whose **Melee** skill meets the configured threshold (default `5`, configurable `0–20`; set to `0` to allow any violent-capable colonist).
  - Optionally auto-unforbids the resulting corpse and nearby dropped items (enabled by default).
- **Right-click action**: Finish off all downed creatures (respects `Shift` to include friendly/colony pawns).

### 5. Harvest Fully Grown
- Designates only **100% mature** harvestable plants for harvest, leaving growing crops undisturbed and clearing conflicting cut orders.
- **Modifiers**:
  - Hold **`Shift`** to target crops/non-tree plants only.
  - Hold **`Ctrl` / `Cmd`** to target trees only.
- **Sacred & Special Tree Protection**: Automatically protects **Anima**, **Gauranlen**, **Polux**, **Harbinger**, and **Archean** trees—as well as any plant flagged `warnIfMarkedForCut` or using `CompTreeConnection`—across *Harvest Fully Grown* and bulk *Harvest* / *Chop Wood* / *Cut Plants* context actions.
- **Right-click actions**: Harvest fully grown plants **on map** or **in home area**.

### 6. Strip Mine
- Drag over un-fogged mineable rock to lay out a configurable cross-shaft mining grid with a live drag preview.
- Opens the **Strip Mine Settings** window on tool pickup (or hold **`Shift`** / click **Configure grid...**) to adjust:
  - **Horizontal / Vertical shaft spacing** (`2–10`, default `3`)
  - **Show this window on tool pickup**
  - **Variable grid offset** (anchor the grid to where you start dragging vs. fixed world coordinates)

### 7. Drafted Hunt
- Adds a **Drafted hunt** toggle gizmo to violent-capable drafted colonists.
- While active, idle drafted colonists automatically target nearby wild animals within weapon range and line of sight.
- **Right-click the gizmo** to quickly toggle:
  - **Finish downed prey**
  - **Hunt-designated animals only**
  - **Auto-unforbid killed prey**

### 8. Right-Click Context Actions & Reverse Gizmos
- **Context Menus**: Tools with a small mouse badge support right-clicking (or pressing **`=`**) for quick map, visible-area, or home-area actions. This extends vanilla **Orders** tools as well:
  - **Mine**: *Mine connected ores* (flood-fills connected ore veins up to a configurable cell cap) / *Select "Strip mine" tool*
  - **Haul**: *Haul everything*
  - **Strip**: *Strip all enemies* (downed hostiles and hostile corpses)
  - **Harvest**: *Harvest all plants* / *Harvest plants in home area*
  - **Chop Wood**: *Chop all wood* / *Chop all wood in home area*
  - **Cut Plants**: *Cut all blighted plants*
  - **Hunt**: *Hunt all animals*
  - **Cancel**: *Cancel all of this type* / *Cancel all building blueprints* / *Cancel all orders on map*
- **Extended Context Hotkey (`=`)**: When no tool is active and objects are selected, pressing **`=`** automatically runs the matching Orders action (*Mine connected ores* → *Cancel all of this type* → *Select similar*).
- **Reverse Designator Gizmos**: Selecting eligible objects shows quick gizmos for *Select similar*, *Haul urgently*, *Finish off*, and *Harvest fully grown*. **Hold `Shift` and click** a reverse gizmo to equip that tool onto your cursor instead of applying it immediately.

---

## Default Keybindings

All hotkeys can be rebound under **Options → Keyboard Configuration → Allow Tool**. By default, **Global Tool Hotkeys** are enabled so hotkeys work even when the Architect Orders tab is closed, and shared bindings such as `Home` are preserved alongside RimWorld's time controls.

| Action | Default Key |
| --- | --- |
| Allow tool | `Z` |
| Forbid tool | `End` |
| Allow everything | `Home` |
| Select similar | `P` |
| Haul urgently | `O` |
| Context action | `=` (`Equals`) |
| Finish off | Unbound (`None`) |
| Harvest fully grown | Unbound (`None`) |
| Strip mine | Unbound (`None`) |

---

## Mod Settings

Open **Options → Mod Settings → Allow Tool** to configure everything live (with a **Reset all settings to defaults** button):

- **General & Interface**: Global hotkeys, context menu mouse badge, context menu watermark, extended context hotkey (`=`), Shift-click reverse gizmo tool pickup, custom high-contrast Allow/Forbid icons, Select Similar limit (`10–500`), and Mine connected ore cell cap (`50–2000`).
- **Haul+ & Finish Off**: `Haul+` column visibility, No Storage Space alert, `Finish` column visibility, Finish Off minimum Melee skill (`0–20`), and auto-unforbid corpses/drops.
- **Drafted Hunt**: Enable gizmo, finish downed prey, Hunt-designated animals only, and auto-unforbid killed prey.
- **Strip Mine**: Horizontal/vertical spacing (`2–10`), open configuration window on pickup, and variable grid offset.
- **Granular Toggles**: Enable or disable individual Architect Orders tools, right-click context providers, and reverse designator gizmos.

---

## Contributing

> [!IMPORTANT]
> **Pull Requests Only:** Due to maintenance overhead, this project **only accepts Pull Requests**. Please do not open standalone Issues, bug reports, or feature requests without an accompanying Pull Request.

If you are submitting a Pull Request:
- Keep the implementation **clean-room**: do not copy code, textures, or audio from the legacy `UnlimitedHugs.AllowTool` mod.
- Ensure all code builds cleanly and unit tests pass using the .NET 10 SDK:
  ```powershell
  dotnet restore AllowTool.slnx
  dotnet build --no-restore -c Debug
  dotnet test --no-restore -c Debug
  ```
- To build the RimWorld release assembly (`1.7/Assemblies/AllowTool.dll`), run:
  ```powershell
  dotnet build AllowTool/AllowTool.csproj -c Release
  ```

---

## License

Licensed under the [MIT License](LICENSE.md).

## Acknowledgments

Inspired by the functionality of the original *Allow Tool* by UnlimitedHugs, re-implemented independently from scratch for RimWorld 1.7+.
