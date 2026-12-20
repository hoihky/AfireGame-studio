# Architecture

**AI-native authoring (engine plan):** see [`AI_NATIVE.md`](AI_NATIVE.md) → afire `docs/AFIRE_AGENT_ARCHITECTURE.md` / `AFIRE_AI_NATIVE_PLAN.md` / `AFIRE_AI_NATIVE_PROGRESS.md`.

## Product name

| Name | What |
|------|------|
| **Afire Studio** | This repo — Avalonia game editor (2D + 3D) |
| **AfireEditor** | Afire engine's C++ in-engine editor (separate binary) |
| **AfireEngine** | Native game engine shared library |

## Solution layout

```text
afire-2deditor/                    # repo folder (rename to afire-studio optional)
├── AfireStudio.sln
├── Directory.Build.props
├── docs/
├── native/
│   ├── CMakeLists.txt
│   ├── include/AfireStudioHost.h
│   └── AfireStudio.NativeHost/
└── src/
    ├── AfireStudio/               # Avalonia executable
    ├── AfireStudio.ViewModels/
    ├── AfireStudio.Application/   # LightMediator handlers
    ├── AfireStudio.Contracts/     # Commands, EditorWorkspaceMode
    ├── AfireStudio.Core/          # DTOs, LightMapper, EditorProject
    └── AfireStudio.Engine/        # IAfireEngineSession, native P/Invoke
```

## Dependency rules

```text
AfireStudio → ViewModels, Application, Engine, SastrugiUI.*, Avalonia

AfireStudio.ViewModels → Application, Contracts, Core

AfireStudio.Application → Contracts, Core, Engine, LightMediator

AfireStudio.Core → LightMapper

AfireStudio.Contracts → LightMediator

AfireStudio.Engine → Contracts, Afire.Bindings (optional)
```

## External references

| Package | Path |
|---------|------|
| SastrugiUI | `../../SastrugiUI/src/...` |
| LightMapper | `../../lightmapper/src/LightMapper/` |
| LightMediator | `../../lightmediator/src/LightMediator/` |
| Afire.Bindings | `../afire-sharp/scripting/bindings/generated/Afire.Bindings/` |

## Workspace mode flow

```text
UI (2D / 3D buttons)
  → SetWorkspaceModeCommand (LightMediator)
  → WorkspaceStore + IAfireEngineSession.SetWorkspaceModeAsync
  → afirestudio_host_set_workspace_mode (native)
  → Engine: swap camera, gizmo, component menu filter
  → WorkspaceModeChangedNotification → refresh hierarchy / toolbar
```

## Native host API

See `native/include/AfireStudioHost.h`:

- `afirestudio_host_create` / `destroy`
- `afirestudio_host_run_frame`
- `afirestudio_host_set_viewport_scissor`
- `afirestudio_host_set_workspace_mode` (`2D` | `3D`)

## Panel map

| Panel | ViewModel | Commands |
|-------|-----------|----------|
| Toolbar | `MainWindowViewModel` | `SetWorkspaceModeCommand` |
| Hierarchy | (future) `HierarchyViewModel` | `SelectEntity`, CRUD |
| Inspector | (future) `InspectorViewModel` | `SetComponentProperty` |
| Viewport | (future) `ViewportViewModel` | `PanCamera`, `PickAt`, gizmo moves |
| Project | (future) `ProjectBrowserViewModel` | `OpenProject`, `ImportAsset` |

## Project file

`project.afire` (JSON):

```json
{
  "format": "afire_project_v1",
  "name": "MyGame",
  "mainScene": "scenes/main.afirescene",
  "assetsRoot": "assets"
}
```

Default asset folders: `sprites/`, `tilesets/`, `models/`, `materials/`, `audio/`, `scripts/`.
