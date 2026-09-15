---
title: Gap analysis
order: 30
---

# Gap Analysis — Spark, SkyUI, LightMapper, LightMediator

What each dependency provides versus what **Spark Studio** (2D + 3D Avalonia editor) requires.

| Repo | Local path |
|------|------------|
| Spark | `../spark` |
| SkyUI | `../skyui` |
| LightMapper | `../lightmapper` |
| LightMediator | `../lightmediator` |

---

## Executive summary

| Project | Fit | Critical gaps for 2D **and** 3D editor |
|---------|-----|----------------------------------------|
| **Spark** | Strong dual runtime: 2D sprites/tilemaps/physics + 3D forward PBR, skinning, terrain | No managed editor host API; `scripting/` missing locally; incomplete serialization; no `RenderTexture`; C++ `SparkEditor` not reusable from Avalonia |
| **SkyUI** | Shell, grids, timeline, diagram | No dock workspace, property grid, 3D viewport chrome, gizmo toolbar icons |
| **LightMapper** | Inspector/hierarchy DTO mapping | Assembly-local; no polymorphic component maps |
| **LightMediator** | Commands, notifications, undo middleware | No built-in undo stack |

**Highest-risk gap:** Vulkan viewport embedding in Avalonia for **both** orthographic 2D and perspective 3D views. Detailed phased plan: [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md).

---

## 1. Spark engine

### 1.1 What Spark provides (editor-relevant)

| Area | 2D | 3D |
|------|----|----|
| Rendering | Sprites, tilemaps, 2D lights, Y-sort | Forward PBR, shadows, SSAO, particles |
| Camera | `Camera2D`, `Camera2DRig` | `Camera`, fly camera, character rig |
| Physics | Rigidbody2D, layers, queries, triggers | Rigidbody3D, basic colliders, triggers |
| Animation | `SpriteAnimator`, 2D FSM | `Animator`, skinned glTF |
| Authoring prototype | Platformer demos | `SceneEditor3DDemo` (pick, gizmo, save) |
| Serialization | Partial `spark_scene_v4` (~28+/64 kinds) | Same format — mesh, lights, skinned mesh handlers exist |
| Interop | `SparkInterop.h` — sprite, tilemap, Camera2D, mesh, lights, animator | Same header |
| Shared lib | `SPARK_BUILD_ENGINE_SHARED` → `SparkEngine` DLL | Same |

### 1.2 Critical gaps

| Gap | 2D impact | 3D impact | Mitigation |
|-----|-----------|-----------|------------|
| **`scripting/` not in local clone** | No C# API | No C# API | Sync upstream; run `generate-csharp-bindings.sh` |
| **No external editor host C API** | Cannot drive engine from Avalonia | Same | `SparkStudio.NativeHost` + background thread |
| **No `RenderTexture` / readback** | Can't show viewport in Avalonia `Image` | Same | Phase 2: child native surface or synced GLFW window |
| **Tilemap / 2D physics serialization** | Scenes don't round-trip | — | Add Spark component handlers |
| **Incomplete 3D handler coverage** | — | Terrain, joints, decals, UI canvas missing | Incremental handlers per `SCENE_AND_RENDERING_GAPS.md` |
| **No asset database** | Manual folder scan | Same | `SparkStudio` project layer (`project.spark`) |
| **C++ `SparkEditor` separate** | Duplicate effort if not coordinated | Already has 3D gizmo prototype | **Port** `SceneEditor3DDemo` + `EditorApplication` patterns into NativeHost, don't fork logic |
| **C# surface < C++** | Many 2D kinds | Many 3D kinds | Expand `SparkInterop.h` |

### 1.3 Important gaps (v1 quality)

| Gap | Notes |
|-----|-------|
| `worldViewportScissor` | Designed for in-engine C++ dock — needs host cooperation for Avalonia |
| Single `SceneRenderParams` view | No split 2D UI + 3D game camera preview side-by-side |
| No prefab API | Editor implements file-based prefabs |
| GPU pick buffer | 3D has `Scene::RaycastPick`; 2D uses bounds — acceptable for v1 |
| Material asset format | Runtime `MaterialComponent` only — need `.sparkmat` convention |
| Animation editor deps | 3D timeline blocked on `ANIMATION_3D_ROADMAP` M1–M3 |

### 1.4 Recommended Spark upstream work (priority)

| P | Task | Unblocks |
|---|------|----------|
| P0 | Ship `scripting/` + CI bindings | Entire Spark Studio |
| P0 | `sparkstudio_host_*` / generic editor host C API | Avalonia embed |
| P0 | Tilemap + 2D physics serialization | 2D save/load |
| P1 | `RenderTexture` or shared texture handle | True in-panel viewport |
| P1 | Expose `SceneEditor3DDemo` gizmo service as library API | 3D move gizmo |
| P1 | Material + terrain serialization handlers | 3D levels |
| P2 | GPU pick id buffer | Faster 3D selection |

### 1.5 Relationship to Spark C++ SparkEditor

Spark's in-repo **SparkEditor** (`spark/editor/`, `SPARK_BUILD_EDITOR`) is a **C++ retained-UI** shell with 3D-first milestones. Spark Studio is the **managed, cross-platform** product editor.

| Capability | C++ SparkEditor | Spark Studio |
|------------|-----------------|--------------|
| UI toolkit | `spark/ui` | Avalonia + SkyUI |
| 2D tilemaps | Not planned in C++ editor M0–M3 | **Primary** in Spark Studio M4 |
| 3D gizmos | Prototype in `SceneEditor3DDemo` | Port via NativeHost M2 |
| Target user | Engine contributors | Game developers |

**Recommendation:** Share **engine services** (serialization, pick, gizmo math) in `spark/editor/` or `spark/scene/` as C++ libraries linked by both hosts — avoid duplicating gizmo/pick code.

---

## 2. SkyUI

### 2.1 Useful today

| Control | 2D use | 3D use |
|---------|--------|--------|
| `SkyNavigationView` / `SkyTabView` | Scene tabs | Scene tabs |
| `SkyVirtualDataGrid` | Asset list, console | Asset list, console |
| `FilterEditor` | Asset search | Asset search |
| `VideoTimeline` | Sprite animation | — (3D timeline TBD) |
| `DiagramSurface` | Dialogue / AI graphs | AI FSM, level flow |
| Theme system | Full editor chrome | Same |

### 2.2 Critical gaps

| Gap | Editor need |
|-----|-------------|
| **Dock workspace** | Resizable Hierarchy / Viewport / Inspector |
| **Property grid** | Transform, Material, Sprite, lights |
| **Virtual tree view** | Deep hierarchies |
| **Asset thumbnail grid** | Sprites + glTF previews |
| **Toolbar / gizmo icons** | 2D brush, 3D translate/rotate |
| **Color / gradient picker** | Materials, lights, sprite tint |

### 2.3 SkyUI roadmap alignment

| SkyUI phase | Spark Studio benefit |
|-------------|---------------------|
| Essentials: dialogs, nav shell | M0–M1 editor chrome |
| `SkyPropertyGrid` | M3 inspector |
| `SkyVirtualTreeView` | M3 hierarchy |
| Data grid 2.0 | Asset browser at scale |

---

## 3. LightMapper

No change from 2D-only analysis — still fit for DTO mapping.

| Gap | Mitigation |
|-----|------------|
| Assembly-local pairs | POCO bridge in `SparkStudio.Core` |
| Polymorphic `ComponentDto` lists | Per-`ComponentKind` DTO + factory |
| 3D adds more component shapes | One `[LightMap]` pair per inspector model |

---

## 4. LightMediator

| Gap | Mitigation |
|-----|------------|
| No undo stack | `IUndoStack` + middleware in `SparkStudio.Application` |
| Mode switch should be undoable | `SetWorkspaceModeCommand` as reversible command (optional) |
| Coalescing for drag gizmos | Middleware for `MoveEntityCommand` |

**New commands for 2D+3D:**

- `SetWorkspaceModeCommand` ✓ (implemented)
- Future: `PaintTileCommand`, `SetMaterialPropertyCommand`, `MoveEntityCommand`

---

## 5. Cross-cutting risks

| Risk | Severity | Notes |
|------|----------|-------|
| Vulkan + Avalonia embed (macOS) | High | Affects both modes — same host |
| 2D/3D mode switch without scene reload | Medium | Engine `EditorApplication::SetWorkspaceMode` pattern exists in Spark docs |
| Duplicate editor code (C++ vs C#) | Medium | Extract shared pick/gizmo to Spark engine |
| Bindings drift | Medium | CI: regenerate `Native.g.cs` |

---

## 6. Ownership matrix

| Gap | Owner | Spark Studio workaround |
|-----|-------|-------------------------|
| Viewport embed | Spark | NativeHost thread |
| 3D gizmo / pick | Spark | Port `SceneEditor3DDemo` |
| 2D tilemap save | Spark | TMX sidecar until handler |
| Property grid UI | SkyUI + Studio | Custom inspector |
| Workspace mode | Studio ✓ | `EditorWorkspaceMode` enum |
| Undo | Studio | LightMediator middleware |
| Asset DB | Studio | `project.spark` |

---

## Related

- [ROADMAP.md](roadmap.md)
- [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md) — C# API layers + Vulkan viewport embedding (Tracks A & B)
- Spark: `docs/SPARK_EDITOR_PLAN.md`, `docs/GUI_EDITOR_ROADMAP.md`, `docs/SCENE_AND_RENDERING_GAPS.md`
