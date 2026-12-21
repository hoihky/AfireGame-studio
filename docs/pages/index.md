---
title: Home
order: 1
---

<div class="hero" id="top">
  <div class="hero-mark" aria-hidden="true">SS</div>
  <div class="hero-text">
    <h1>Afire Studio</h1>
    <p class="hero-tagline">
      A cross-platform <strong>C# Avalonia</strong> game editor for <strong>2D and 3D</strong> games
      built on the <a href="https://github.com/hoihky/AfireGame">Afire</a> engine — one workspace for
      platformers, top-down games, and 3D action levels without switching tools.
    </p>
    <ul class="skill-list" aria-label="Technologies">
      <li>Avalonia 12</li>
      <li>.NET 10</li>
      <li>SastrugiUI</li>
      <li>LightMediator</li>
      <li>2D + 3D</li>
      <li>MIT</li>
    </ul>
    <div class="hero-links">
      <a href="https://github.com/hoihky/afire-studio" target="_blank" rel="noopener">GitHub repository ↗</a>
      <a href="#quick-start">Quick start</a>
      <a href="#architecture">Architecture</a>
      <a href="#docs">Documentation</a>
    </div>
  </div>
</div>

<p class="disclaimer">
  <strong>Disclaimer:</strong> Afire Studio is an experimental, work-in-progress prototype.
  Features are incomplete, the native viewport is not production-ready, and build steps may change.
  Not recommended for production game authoring yet.
</p>

## Overview {#overview}

Afire Studio is the **managed, cross-platform** authoring product for Afire. It complements Afire's
in-engine C++ **AfireEditor** — same engine services, different UI shell.

<div class="pillar-grid">
  <article class="pillar-card"><h3>Unified authoring</h3><p>Switch 2D / 3D workspace mode without changing project file, hierarchy, or asset browser.</p></article>
  <article class="pillar-card"><h3>Afire-native</h3><p>Scenes map to Afire ECS — sprites, tilemaps, meshes, lights, physics, and animation.</p></article>
  <article class="pillar-card"><h3>Professional workflow</h3><p>Docked panels, undo/redo, play-in-editor, and asset pipeline on the roadmap toward Godot/Unity entry workflow.</p></article>
  <article class="pillar-card"><h3>Scripting-ready</h3><p>Game logic in C# (<code>Afire.Scripting</code>) or C++; the editor orchestrates build and play-in-editor.</p></article>
</div>

## Architecture {#architecture}

```text
┌──────────────────────────────────────────────────────────────────────┐
│  AfireStudio (Avalonia + SastrugiUI)                                      │
│  ┌─────────────┬──────────────────────────────┬──────────────────┐   │
│  │ Hierarchy   │  Scene viewport (2D / 3D)    │  Inspector       │   │
│  │ Project     │  [Afire Vulkan render]       │  Tilemap / Mat    │   │
│  │ Console     │                              │  Animation       │   │
│  └─────────────┴──────────────────────────────┴──────────────────┘   │
├──────────────────────────────────────────────────────────────────────┤
│  AfireStudio.Application — LightMediator commands, undo, services     │
│  AfireStudio.Core — domain DTOs + LightMapper                         │
├──────────────────────────────────────────────────────────────────────┤
│  AfireStudio.Engine → Afire.Bindings → AfireInterop (C ABI)          │
├──────────────────────────────────────────────────────────────────────┤
│  AfireStudio.NativeHost → AfireEngine (shared library)               │
└──────────────────────────────────────────────────────────────────────┘
```

| Layer | Role |
|-------|------|
| **AfireStudio** | Avalonia executable, SastrugiUI chrome, docked editor panels |
| **Application** | LightMediator handlers, project store, selection, workspace mode |
| **Engine** | `IAfireEngineSession`, native host P/Invoke, optional Afire.Bindings |
| **NativeHost** | `afirestudio_host_*` C API — frame loop, viewport scissor, workspace mode |

See [Architecture](architecture.md) for solution layout, dependency rules, and panel map.

## Quick start {#quick-start}

**Prerequisites:** .NET 10 SDK, CMake 3.28+, sibling repos (`afire`, `sastrugiui`, `lightmapper`, `lightmediator`).

```bash
dotnet build AfireStudio.sln
dotnet run --project src/AfireStudio/AfireStudio.csproj
```

Build the native host stub (optional — enables `NativeAfireEngineSession` when the library is present):

```bash
./build-native-host.sh
```

Use **2D / 3D** toolbar buttons to switch workspace mode. **Open sample project** creates a temporary `project.afire`.

## Workspace modes {#workspace-modes}

| Mode | Default camera | Primary tools | Typical components |
|------|----------------|---------------|-------------------|
| **2D** | `Camera2D` | Tile brush, sprite pick, 2D gizmo | Sprite, Tilemap, Rigidbody2D, SpriteAnimator |
| **3D** | Fly camera / `Camera` | Ray pick, translate gizmo | Mesh, Material, lights, Rigidbody3D, Animator |

Mode switches update the viewport controller, add-component menu filter, gizmo behavior, and new-scene templates — while sharing the same project file, hierarchy, undo stack, and asset browser.

## Screenshots

Live product captures from the Avalonia shell (ForgeEmber theme). More shots will land under `docs/screenshots/` as features ship.

<div class="showcase-grid" aria-label="Afire Studio screenshots">
  <figure class="showcase-card showcase-card-wide">
    <img src="screenshots/screenshot-ide.png" alt="Afire Studio IDE — Hierarchy, Viewport, and Agent panels in ForgeEmber charcoal and ember chrome" width="1280" height="720" loading="lazy" decoding="async">
    <figcaption><strong>Editor shell</strong> Docked Hierarchy, Viewport, and Agent (Mesh prompt) with 2D/3D workspace switch — ForgeEmber charcoal + ember accent.</figcaption>
  </figure>
</div>

## Look and feel — ForgeEmber

Afire Studio opts into SastrugiUI’s **ForgeEmber** preset: charcoal IDE chrome (`#0E0E10`–`#24242C`), ember accent (`#FF6A3D`), compact density, and 6–10px control radii — not the consumer ContentFirstDark pills/purple Aurora look.

Mockups used as the visual target (see `docs/design/forge-ember/`):

<div class="showcase-grid" aria-label="ForgeEmber design mockups">
  <figure class="showcase-card showcase-card-wide">
    <img src="design/forge-ember/forge-ember-studio-shell.jpg" alt="ForgeEmber Studio shell mockup — charcoal chrome, ember accent, docked Hierarchy Viewport Inspector" width="1280" height="720" loading="lazy" decoding="async">
    <figcaption><strong>Studio shell</strong> Viewport-first layout with quiet dock chrome and ember selection cues.</figcaption>
  </figure>
  <figure class="showcase-card">
    <img src="design/forge-ember/forge-ember-controls.jpg" alt="ForgeEmber control chrome mockup — dense buttons, fields, and tabs" width="1280" height="720" loading="lazy" decoding="async">
    <figcaption><strong>Controls</strong> Flat fields and 8px radii for tool UI density.</figcaption>
  </figure>
  <figure class="showcase-card">
    <img src="design/forge-ember/compare-aurora-vs-forge-ember.jpg" alt="Comparison of ContentFirstDark Aurora purple versus ForgeEmber charcoal and ember" width="1280" height="720" loading="lazy" decoding="async">
    <figcaption><strong>vs ContentFirstDark</strong> Aurora violet / pills (left) vs ForgeEmber charcoal / ember (right).</figcaption>
  </figure>
</div>

Design notes: [ForgeEmber.md](design/forge-ember/ForgeEmber.md) · [PLAN.md](design/forge-ember/PLAN.md)

## Milestones {#milestones}

| Milestone | Outcome |
|-----------|---------|
| **M0** | Shell + 2D/3D mode switch |
| **M1** | Project open/save |
| **M2** | Both viewports interactive |
| **M3** | Full inspector + undo |
| **M4** | 2D tilemaps |
| **M5** | 3D materials + animation basics |
| **M6** | PIE + export |

Full feature catalog and phased plan: [Development roadmap](roadmap.md).

## Documentation {#docs}

| Document | Description |
|----------|-------------|
| [Architecture](architecture.md) | Solution layout, workspace mode flow, native host API |
| [Development roadmap](roadmap.md) | Feature catalog, phases, milestones |
| [Gap analysis](gap-analysis.md) | Afire, SastrugiUI, LightMapper, LightMediator gaps |
| [Screenshots](screenshots/) | Live IDE captures |
| [ForgeEmber mockups](design/forge-ember/) | Studio look &amp; feel target (shell, controls, compare) |
| [Afire engine](https://github.com/hoihky/AfireGame) | C++23 Vulkan game engine |
| [SastrugiUI](https://github.com/hoihky/SastrugiUI) | Avalonia UI library used by the editor shell |

## Related projects {#related}

| Project | Relationship |
|---------|--------------|
| [Afire](https://github.com/hoihky/AfireGame) | Game engine runtime (`AfireEngine` shared library) |
| [SastrugiUI](https://github.com/hoihky/SastrugiUI) | Editor UI toolkit |
| [LightMediator](https://github.com/hoihky/lightmediator) | Commands, notifications, undo middleware |
| [LightMapper](https://github.com/hoihky/lightmapper) | DTO mapping for inspector and hierarchy |
| [MDWeb](https://github.com/hoihky/MDWeb) | Static site generator for this documentation |
