---
title: Architecture
order: 10
---

# Architecture

## Product name

| Name | What |
|------|------|
| **Spark Studio** | This repo — Avalonia game editor (2D + 3D) |
| **SparkEditor** | Spark engine's C++ in-engine editor (separate binary) |
| **SparkEngine** | Native game engine shared library |

## Solution layout

```text
spark-studio/
├── SparkStudio.sln
├── Directory.Build.props
├── docs/
├── native/
│   ├── CMakeLists.txt
│   ├── include/SparkStudioHost.h
│   └── SparkStudio.NativeHost/
└── src/
    ├── SparkStudio/               # Avalonia executable
    ├── SparkStudio.ViewModels/
    ├── SparkStudio.Application/   # LightMediator handlers
    ├── SparkStudio.Contracts/     # Commands, EditorWorkspaceMode
    ├── SparkStudio.Core/          # DTOs, LightMapper, EditorProject
    └── SparkStudio.Engine/        # ISparkEngineSession, native P/Invoke
```

## Dependency rules

```text
SparkStudio → ViewModels, Application, Engine, SkyUI.*, Avalonia

SparkStudio.ViewModels → Application, Contracts, Core

SparkStudio.Application → Contracts, Core, Engine, LightMediator

SparkStudio.Core → LightMapper

SparkStudio.Contracts → LightMediator

SparkStudio.Engine → Contracts, Spark.Bindings (optional)
```

## External references

Sibling repositories (clone next to this repo):

| Package | Location |
|---------|----------|
| SkyUI | `../skyui/src/...` |
| LightMapper | `../lightmapper/src/LightMapper/` |
| LightMediator | `../lightmediator/src/LightMediator/` |
| Spark.Bindings | `../spark/scripting/bindings/generated/Spark.Bindings/` |

## Workspace mode flow

```text
UI (2D / 3D buttons)
  → SetWorkspaceModeCommand (LightMediator)
  → WorkspaceStore + ISparkEngineSession.SetWorkspaceModeAsync
  → sparkstudio_host_set_workspace_mode (native)
  → Engine: swap camera, gizmo, component menu filter
  → WorkspaceModeChangedNotification → refresh hierarchy / toolbar
```

## Native host API

See `native/include/SparkStudioHost.h`:

- `sparkstudio_host_create` / `destroy`
- `sparkstudio_host_run_frame`
- `sparkstudio_host_set_viewport_scissor`
- `sparkstudio_host_set_workspace_mode` (`2D` | `3D`)

## Panel map

| Panel | ViewModel | Commands |
|-------|-----------|----------|
| Toolbar | `MainWindowViewModel` | `SetWorkspaceModeCommand` |
| Hierarchy | (future) `HierarchyViewModel` | `SelectEntity`, CRUD |
| Inspector | (future) `InspectorViewModel` | `SetComponentProperty` |
| Viewport | (future) `ViewportViewModel` | `PanCamera`, `PickAt`, gizmo moves |
| Project | (future) `ProjectBrowserViewModel` | `OpenProject`, `ImportAsset` |

## Project file

`project.spark` (JSON):

```json
{
  "format": "spark_project_v1",
  "name": "MyGame",
  "mainScene": "scenes/main.sparkscene",
  "assetsRoot": "assets"
}
```

Default asset folders: `sprites/`, `tilesets/`, `models/`, `materials/`, `audio/`, `scripts/`.
