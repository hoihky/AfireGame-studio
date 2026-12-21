# Gap Analysis — Afire, SastrugiUI, LightMapper, LightMediator

What each dependency provides versus what **Afire Studio** (2D + 3D Avalonia editor) requires.

| Repo | Local path |
|------|------------|
| Afire | `../afire` |
| SastrugiUI | `../SastrugiUI` |
| LightMapper | `../lightmapper` |
| LightMediator | `../lightmediator` |

---

## Executive summary

| Project | Fit | Critical gaps for 2D **and** 3D editor |
|---------|-----|----------------------------------------|
| **Afire** | Strong dual runtime: 2D sprites/tilemaps/physics + 3D forward PBR, skinning, terrain | No managed editor host API; `scripting/` missing locally; incomplete serialization; no `RenderTexture`; C++ `AfireEditor` not reusable from Avalonia |
| **SastrugiUI** | Shell, dock, property grid, tree, timeline, diagram; **ForgeEmber** Studio theme | Asset thumbnail grid, gizmo toolbar icons, 3D viewport chrome polish |
| **LightMapper** | Inspector/hierarchy DTO mapping | Assembly-local; no polymorphic component maps |
| **LightMediator** | Commands, notifications, undo middleware | No built-in undo stack |

**Highest-risk gap:** Vulkan viewport embedding in Avalonia for **both** orthographic 2D and perspective 3D views. Detailed phased plan: [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md).

---

## 1. Afire engine

### 1.1 What Afire provides (editor-relevant)

| Area | 2D | 3D |
|------|----|----|
| Rendering | Sprites, tilemaps, 2D lights, Y-sort | Forward PBR, shadows, SSAO, particles |
| Camera | `Camera2D`, `Camera2DRig` | `Camera`, fly camera, character rig |
| Physics | Rigidbody2D, layers, queries, triggers | Rigidbody3D, basic colliders, triggers |
| Animation | `SpriteAnimator`, 2D FSM | `Animator`, skinned glTF |
| Authoring prototype | Platformer demos | `SceneEditor3DDemo` (pick, gizmo, save) |
| Serialization | Partial `afire_scene_v4` (~28+/64 kinds) | Same format — mesh, lights, skinned mesh handlers exist |
| Interop | `AfireInterop.h` — sprite, tilemap, Camera2D, mesh, lights, animator | Same header |
| Shared lib | `AFIRE_BUILD_ENGINE_SHARED` → `AfireEngine` DLL | Same |

### 1.2 Critical gaps

| Gap | 2D impact | 3D impact | Mitigation |
|-----|-----------|-----------|------------|
| **`scripting/` not in local clone** | No C# API | No C# API | Sync upstream; run `generate-csharp-bindings.sh` |
| **No external editor host C API** | Cannot drive engine from Avalonia | Same | `AfireStudio.NativeHost` + background thread |
| **No `RenderTexture` / readback** | Can't show viewport in Avalonia `Image` | Same | Phase 2: child native surface or synced GLFW window |
| **Tilemap / 2D physics serialization** | Scenes don't round-trip | — | Add Afire component handlers |
| **Incomplete 3D handler coverage** | — | Terrain, joints, decals, UI canvas missing | Incremental handlers per `SCENE_AND_RENDERING_GAPS.md` |
| **No asset database** | Manual folder scan | Same | `AfireStudio` project layer (`project.afire`) |
| **C++ `AfireEditor` separate** | Duplicate effort if not coordinated | Already has 3D gizmo prototype | **Port** `SceneEditor3DDemo` + `EditorApplication` patterns into NativeHost, don't fork logic |
| **C# surface < C++** | Many 2D kinds | Many 3D kinds | Expand `AfireInterop.h` |

### 1.3 Important gaps (v1 quality)

| Gap | Notes |
|-----|-------|
| `worldViewportScissor` | Designed for in-engine C++ dock — needs host cooperation for Avalonia |
| Single `SceneRenderParams` view | No split 2D UI + 3D game camera preview side-by-side |
| No prefab API | Editor implements file-based prefabs |
| GPU pick buffer | 3D has `Scene::RaycastPick`; 2D uses bounds — acceptable for v1 |
| Material asset format | Runtime `MaterialComponent` only — need `.afiremat` convention |
| Animation editor deps | 3D timeline blocked on `ANIMATION_3D_ROADMAP` M1–M3 |

### 1.4 Recommended Afire upstream work (priority)

| P | Task | Unblocks |
|---|------|----------|
| P0 | Ship `scripting/` + CI bindings | Entire Afire Studio |
| P0 | `afirestudio_host_*` / generic editor host C API | Avalonia embed |
| P0 | Tilemap + 2D physics serialization | 2D save/load |
| P1 | `RenderTexture` or shared texture handle | True in-panel viewport |
| P1 | Expose `SceneEditor3DDemo` gizmo service as library API | 3D move gizmo |
| P1 | Material + terrain serialization handlers | 3D levels |
| P2 | GPU pick id buffer | Faster 3D selection |

### 1.5 Relationship to Afire C++ AfireEditor

Afire's in-repo **AfireEditor** (`afire_editor/`, `AFIRE_BUILD_EDITOR`) is a **C++ retained-UI** shell with 3D-first milestones. Afire Studio is the **managed, cross-platform** product editor.

| Capability | C++ AfireEditor | Afire Studio |
|------------|-----------------|--------------|
| UI toolkit | `afire/ui` | Avalonia + SastrugiUI |
| 2D tilemaps | Not planned in C++ editor M0–M3 | **Primary** in Afire Studio M4 |
| 3D gizmos | Prototype in `SceneEditor3DDemo` | Port via NativeHost M2 |
| Target user | Engine contributors | Game developers |

**Recommendation:** Share **engine services** (serialization, pick, gizmo math) in `afire_editor/` or `afire/scene/` as C++ libraries linked by both hosts — avoid duplicating gizmo/pick code.

---

## 2. SastrugiUI

### 2.1 Useful today

| Control | 2D use | 3D use |
|---------|--------|--------|
| `SastrugiDockManager` / document well | Hierarchy / Viewport / Inspector | Same |
| `SastrugiPropertyGrid` | Component inspector | Same |
| `SastrugiVirtualTreeView` | Hierarchy | Same |
| `SastrugiVirtualDataGrid` | Asset list, console | Asset list, console |
| `FilterEditor` | Asset search | Asset search |
| `VideoTimeline` | Sprite animation | — (3D timeline TBD) |
| `DiagramSurface` | Dialogue / AI graphs | AI FSM, level flow |
| **ForgeEmber** theme preset | Studio chrome (charcoal + ember) | Same |

### 2.2 Critical gaps

| Gap | Editor need |
|-----|-------------|
| **Asset thumbnail grid** | Sprites + glTF previews |
| **Toolbar / gizmo icons** | 2D brush, 3D translate/rotate |
| **Color / gradient picker polish** | Materials, lights, sprite tint |
| **Visual polish follow-ups** | ForgeEmber already landed; deepen inspector templates / status bar |

### 2.3 SastrugiUI roadmap alignment

| SastrugiUI phase | Afire Studio benefit |
|-------------|---------------------|
| Essentials: dialogs, nav shell | M0–M1 editor chrome |
| Dock + `SastrugiPropertyGrid` + `SastrugiVirtualTreeView` | **Present** — wire deeper inspector templates |
| ForgeEmber preset | Studio look & feel (vs ContentFirstDark LOB) |
| Data grid 2.0 | Asset browser at scale |

---

## 3. LightMapper

No change from 2D-only analysis — still fit for DTO mapping.

| Gap | Mitigation |
|-----|------------|
| Assembly-local pairs | POCO bridge in `AfireStudio.Core` |
| Polymorphic `ComponentDto` lists | Per-`ComponentKind` DTO + factory |
| 3D adds more component shapes | One `[LightMap]` pair per inspector model |

---

## 4. LightMediator

| Gap | Mitigation |
|-----|------------|
| No undo stack | `IUndoStack` + middleware in `AfireStudio.Application` |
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
| 2D/3D mode switch without scene reload | Medium | Engine `EditorApplication::SetWorkspaceMode` pattern exists in Afire docs |
| Duplicate editor code (C++ vs C#) | Medium | Extract shared pick/gizmo to Afire engine |
| Bindings drift | Medium | CI: regenerate `Native.g.cs` |

---

## 6. Ownership matrix

| Gap | Owner | Afire Studio workaround |
|-----|-------|-------------------------|
| Viewport embed | Afire | NativeHost thread |
| 3D gizmo / pick | Afire | Port `SceneEditor3DDemo` |
| 2D tilemap save | Afire | TMX sidecar until handler |
| Property grid UI | SastrugiUI + Studio | Custom inspector |
| Workspace mode | Studio ✓ | `EditorWorkspaceMode` enum |
| Undo | Studio | LightMediator middleware |
| Asset DB | Studio | `project.afire` |

---

## Related

- [ROADMAP.md](./ROADMAP.md)
- [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md) — C# API layers + Vulkan viewport embedding (Tracks A & B)
- Afire: `docs/AFIRE_EDITOR_PLAN.md`, `docs/GUI_EDITOR_ROADMAP.md`, `docs/SCENE_AND_RENDERING_GAPS.md`
