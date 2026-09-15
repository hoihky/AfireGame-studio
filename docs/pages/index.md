---
title: Home
order: 1
---

<div class="hero" id="top">
  <div class="hero-mark" aria-hidden="true">SS</div>
  <div class="hero-text">
    <h1>Spark Studio</h1>
    <p class="hero-tagline">
      A cross-platform <strong>C# Avalonia</strong> game editor for <strong>2D and 3D</strong> games
      built on the <a href="https://github.com/hoihky/spark">Spark</a> engine — one workspace for
      platformers, top-down games, and 3D action levels without switching tools.
    </p>
    <ul class="skill-list" aria-label="Technologies">
      <li>Avalonia 12</li>
      <li>.NET 10</li>
      <li>SkyUI</li>
      <li>LightMediator</li>
      <li>2D + 3D</li>
      <li>MIT</li>
    </ul>
    <div class="hero-links">
      <a href="https://github.com/hoihky/spark-studio" target="_blank" rel="noopener">GitHub repository ↗</a>
      <a href="#quick-start">Quick start</a>
      <a href="#architecture">Architecture</a>
      <a href="#docs">Documentation</a>
    </div>
  </div>
</div>

<p class="disclaimer">
  <strong>Disclaimer:</strong> Spark Studio is an experimental, work-in-progress prototype.
  Features are incomplete, the native viewport is not production-ready, and build steps may change.
  Not recommended for production game authoring yet.
</p>

## Overview {#overview}

Spark Studio is the **managed, cross-platform** authoring product for Spark. It complements Spark's
in-engine C++ **SparkEditor** — same engine services, different UI shell.

<div class="pillar-grid">
  <article class="pillar-card"><h3>Unified authoring</h3><p>Switch 2D / 3D workspace mode without changing project file, hierarchy, or asset browser.</p></article>
  <article class="pillar-card"><h3>Spark-native</h3><p>Scenes map to Spark ECS — sprites, tilemaps, meshes, lights, physics, and animation.</p></article>
  <article class="pillar-card"><h3>Professional workflow</h3><p>Docked panels, undo/redo, play-in-editor, and asset pipeline on the roadmap toward Godot/Unity entry workflow.</p></article>
  <article class="pillar-card"><h3>Scripting-ready</h3><p>Game logic in C# (<code>Spark.Scripting</code>) or C++; the editor orchestrates build and play-in-editor.</p></article>
</div>

## Architecture {#architecture}

```text
┌──────────────────────────────────────────────────────────────────────┐
│  SparkStudio (Avalonia + SkyUI)                                      │
│  ┌─────────────┬──────────────────────────────┬──────────────────┐   │
│  │ Hierarchy   │  Scene viewport (2D / 3D)    │  Inspector       │   │
│  │ Project     │  [Spark Vulkan render]       │  Tilemap / Mat    │   │
│  │ Console     │                              │  Animation       │   │
│  └─────────────┴──────────────────────────────┴──────────────────┘   │
├──────────────────────────────────────────────────────────────────────┤
│  SparkStudio.Application — LightMediator commands, undo, services     │
│  SparkStudio.Core — domain DTOs + LightMapper                         │
├──────────────────────────────────────────────────────────────────────┤
│  SparkStudio.Engine → Spark.Bindings → SparkInterop (C ABI)          │
├──────────────────────────────────────────────────────────────────────┤
│  SparkStudio.NativeHost → SparkEngine (shared library)               │
└──────────────────────────────────────────────────────────────────────┘
```

| Layer | Role |
|-------|------|
| **SparkStudio** | Avalonia executable, SkyUI chrome, docked editor panels |
| **Application** | LightMediator handlers, project store, selection, workspace mode |
| **Engine** | `ISparkEngineSession`, native host P/Invoke, optional Spark.Bindings |
| **NativeHost** | `sparkstudio_host_*` C API — frame loop, viewport scissor, workspace mode |

See [Architecture](architecture.md) for solution layout, dependency rules, and panel map.

## Quick start {#quick-start}

**Prerequisites:** .NET 10 SDK, CMake 3.28+, sibling repos (`spark`, `skyui`, `lightmapper`, `lightmediator`).

```bash
dotnet build SparkStudio.sln
dotnet run --project src/SparkStudio/SparkStudio.csproj
```

Build the native host stub (optional — enables `NativeSparkEngineSession` when the library is present):

```bash
./build-native-host.sh
```

Use **2D / 3D** toolbar buttons to switch workspace mode. **Open sample project** creates a temporary `project.spark`.

## Workspace modes {#workspace-modes}

| Mode | Default camera | Primary tools | Typical components |
|------|----------------|---------------|-------------------|
| **2D** | `Camera2D` | Tile brush, sprite pick, 2D gizmo | Sprite, Tilemap, Rigidbody2D, SpriteAnimator |
| **3D** | Fly camera / `Camera` | Ray pick, translate gizmo | Mesh, Material, lights, Rigidbody3D, Animator |

Mode switches update the viewport controller, add-component menu filter, gizmo behavior, and new-scene templates — while sharing the same project file, hierarchy, undo stack, and asset browser.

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
| [Gap analysis](gap-analysis.md) | Spark, SkyUI, LightMapper, LightMediator gaps |
| [Spark engine](https://github.com/hoihky/spark) | C++23 Vulkan game engine |
| [SkyUI](https://github.com/hoihky/skyui) | Avalonia UI library used by the editor shell |

## Related projects {#related}

| Project | Relationship |
|---------|--------------|
| [Spark](https://github.com/hoihky/spark) | Game engine runtime (`SparkEngine` shared library) |
| [SkyUI](https://github.com/hoihky/skyui) | Editor UI toolkit |
| [LightMediator](https://github.com/hoihky/lightmediator) | Commands, notifications, undo middleware |
| [LightMapper](https://github.com/hoihky/lightmapper) | DTO mapping for inspector and hierarchy |
| [MDWeb](https://github.com/hoihky/MDWeb) | Static site generator for this documentation |
