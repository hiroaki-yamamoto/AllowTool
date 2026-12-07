---
id: requirements
title: Requirement Analysis
content: Requirement Analysis memo for this mod
---

# Overview

This repository re-implements AllowTool (Workshop ID: `761421485`; hereafter referred to as the legacy version) for RimWorld 1.7+ using an independent clean-room design built natively on RimWorld APIs and Harmony.

# Required Resources

- Clean-room C# and XML implementation achieving functional parity with the legacy version (custom Architect Orders designators, reverse designators, right-click context menus and hotkeys, `Haul+` and `Finish` work types, Drafted Hunt, Strip Mine configuration, No Storage Space alert, loading tips, localization, and native Mod Settings).
- Original UI textures (designator icons, drag highlights, world designation overlays, Drafted Hunt gizmo, Weapon Glint mote, context badges/watermarks, and mod preview/icon) without copying any legacy assets.
- Automated unit tests validating pure logic modules independently of the RimWorld/Unity runtime.

# Notes

- Aim to achieve equivalent functionality using a cleaner, modern architecture distinct from the legacy version (no runtime reflection where compile-time registries or public APIs suffice, thread-safe shared state, and bounded time/space complexity).
- Including HugsLib (Workshop ID: `818773962`) as a dependency is **prohibited**; Harmony (`brrainz.harmony`) is the only required mod dependency, and legacy `UnlimitedHugs.AllowTool` is marked incompatible.
- Copying any resources (textures and sounds) from the legacy version is **prohibited**.
  - Textures must be generated separately.
  - Sounds must reuse existing vanilla RimWorld `SoundDef`s (no custom audio files shipped).
- Preserve compatibility with RimWorld 1.7 gameplay and common ecosystem interactions:
  - Protect sacred/special trees (Anima, Gauranlen, Polux, Harbinger, Archean, `warnIfMarkedForCut`, and `CompTreeConnection` plants) from bulk harvest/cut tools.
  - Preserve shared key bindings (such as `Home`) when RimWorld's time controls consume `KeyDown` events before AllowTool hotkeys run.
  - Support optional soft interoperability with *Pick Up And Haul* via public `WorkGiverDef` lookup without taking a hard dependency.
