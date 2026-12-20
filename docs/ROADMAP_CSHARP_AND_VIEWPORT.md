# Afire Studio — C# API & Vulkan Viewport Roadmap

Focused development plan for the two highest-risk gaps blocking Afire Studio: a **managed editor API** on top of Afire, and **Vulkan viewport embedding** in Avalonia for orthographic 2D and perspective 3D views.

**Status:** Draft for review.

> See also the product-wide [ROADMAP.md](./ROADMAP.md) and dependency analysis in [GAP_ANALYSIS.md](./GAP_ANALYSIS.md).

---

## Context

| Area | Today | Gap |
|------|--------|-----|
| **C# API** | `AfireInterop.h` C ABI exists in Afire (`include/afire/scripting/`), but `scripting/` bindings, CMake targets, and samples were removed; Studio uses `NullAfireEngineSession` | No buildable, editor-oriented managed surface |
| **Viewport** | Avalonia placeholder panel; `worldViewportScissor` works in C++ `EditorApplication`; no `RenderTexture` or surface-sharing API | Cannot show live 2D/3D scene inside the editor shell |

These two tracks are **parallel but coupled**: viewport Phase 1 only needs a thin host C API; full editor features need the C# API. The critical path is **host + viewport first**, then **expand C# surface in layers**.

---

## Design principles

### 1. Two C# API layers (don't expose raw interop to UI)

```text
AfireStudio (Avalonia)
    └── AfireStudio.Engine          ← session facade (already planned)
            └── Afire.Editor        ← hand-written, editor-ergonomic (NEW)
                    └── Afire.Bindings  ← ClangSharp-generated from C headers (RESTORE)
                            └── AfireInterop.dll + AfireStudio.NativeHost.dll
                                    └── AfireEngine.dylib
```

- **`Afire.Bindings`**: 1:1 C ABI, blittable structs, `unsafe` P/Invoke — regenerated in CI.
- **`Afire.Editor`**: stable editor API (`IEditorScene`, `IEditorViewport`, `IEditorSelection`) — what ViewModels call.
- **`AfireStudio.Engine`**: wires Avalonia lifecycle, threading, and DTO mapping (LightMapper).

### 2. Two native C ABIs (split game vs editor)

| ABI | Owner | Purpose |
|-----|--------|---------|
| **`afire_*`** (`AfireInterop.h`) | Afire engine | Runtime: world, components, scene submit, physics queries |
| **`afirestudio_host_*`** (`AfireStudioHost.h`) | Afire Studio native host | Editor host: frame loop, viewport rect, workspace mode, pick, gizmo, PIE |

Avoid bloating `AfireInterop.h` with editor-only calls. Shared engine services (pick math, gizmo, serialization) live in C++ (`afire_editor/` or `afire/scene/`) and are called from **both** `SceneEditor3DDemo` and `NativeHost`.

### 3. Viewport: staged embedding (don't block M2 on perfect compositing)

| Stage | Technique | Quality | Risk |
|-------|-----------|---------|------|
| **V0** | Synced child native surface (`NativeControlHost`) | Good enough for alpha | Low |
| **V1** | Same + `worldViewportScissor` + DPI-aware rects | Production v1 | Medium |
| **V2** | Offscreen `AfireRenderTarget` → shared GPU handle → Avalonia | True compositing | High (macOS MoltenVK) |

---

## Track A — C# API for Afire Studio

### Phase A0 — Restore the binding pipeline (Afire repo, ~2 weeks)

**Goal:** `dotnet build` produces `Afire.Bindings.dll` from current `AfireInterop.h`.

| Task | Repo | Deliverable |
|------|------|-------------|
| Restore `scripting/bindings/` tree (generator + `bindings.config.json`) | Afire | `tools/generate-csharp-bindings.sh` works again |
| Re-add CMake target `AfireInterop` shared lib (`AFIRE_SHARP_BUILD_SCRIPT_HOST=ON`) | Afire | `libAfireInterop.dylib` links `AfireEngine` |
| CI: regenerate + compile bindings on `AfireInterop.h` change | Afire | Drift fails build |
| Conditional project ref in `AfireStudio.Engine.csproj` | Studio | `AfireBindingsAvailable=true` when sibling exists |

**Success:** Studio can `DllImport` `afire_scene_create`, `afire_world_add_component`, etc. from a smoke test.

**Note:** Do **not** restore CoreCLR `AfireScriptHost` / game scripting yet — Studio needs **editor interop**, not PIE scripting, in this phase.

---

### Phase A1 — Editor host C API v1 (Afire + Studio native, ~3 weeks)

**Goal:** Native host drives engine without Avalonia viewport yet (headless or separate window).

Extend `AfireStudioHost.h`:

```c
// Lifecycle
afirestudio_host_load_scene(host, path);
afirestudio_host_save_scene(host, path);
afirestudio_host_get_last_error(host);

// Scene graph (editor)
afirestudio_host_get_hierarchy_json(host, buffer, capacity);  // or chunked iterator
afirestudio_host_create_entity(host, parent_id, name);
afirestudio_host_destroy_entity(host, entity_id);
afirestudio_host_set_selection(host, entity_id);

// Workspace
afirestudio_host_set_workspace_mode(host, AfireStudioWorkspaceMode_2D | _3D);

// Frame
afirestudio_host_run_frame(host);  // tick + render (to hidden or child surface)
afirestudio_host_set_viewport_scissor(host, rect);
```

Implement in `AfireStudio.NativeHost` by linking `AfireEngine` and reusing patterns from `EditorApplication` and `SceneEditor3DDemo`.

| Task | Owner |
|------|-------|
| Link `AfireEngine` in `native/CMakeLists.txt` | Studio |
| Background render thread + message queue for UI commands | Studio |
| `NativeAfireEngineSession` with P/Invoke | Studio |
| Port hierarchy walk from `HierarchyPanel` / `GameWorld` traversal | Afire |

**Success:** Studio hierarchy panel shows **live** scene entities after Open Scene; 2D/3D toggle changes camera policy.

---

### Phase A2 — `Afire.Editor` managed API v1 (~3 weeks)

**Goal:** ViewModels never touch `Afire.Bindings` directly.

```csharp
public interface IAfireEditorSession
{
    EditorWorkspaceMode WorkspaceMode { get; set; }
    IReadOnlyList<HierarchyNode> GetHierarchy();
    Guid? SelectedEntityId { get; set; }
    Task LoadSceneAsync(string path, CancellationToken ct);
    Task SaveSceneAsync(string path, CancellationToken ct);
    EntityId CreateEntity(string name, EntityId? parent = null);
    void DestroyEntity(EntityId id);
}

public interface IComponentInspector
{
    IReadOnlyList<ComponentDescriptor> GetComponents(EntityId id);
    T GetComponent<T>(EntityId id) where T : IEditorComponent;
    void SetComponent<T>(EntityId id, T component);
}
```

| Surface | Source | Priority |
|---------|--------|----------|
| Transform, name, parent/children | `afire_*` + host | P0 |
| Sprite, Camera2D, Mesh, Material, lights | `afire_*` component getters/setters | P0 |
| Tilemap, Rigidbody2D, colliders 2D | Expand `AfireInterop.h` + handlers | P1 |
| Terrain, joints, Animator, UI canvas | Incremental | P2 |

**Interop expansion rule:** Add to `AfireInterop.h` only when Studio needs **runtime mutation**; read-only editor metadata can stay in host JSON/protobuf initially.

---

### Phase A3 — Serialization parity (~4 weeks, overlaps Studio M1)

**Goal:** Load/save `afire_scene_v4` from C# with 2D + core 3D round-trip.

| Afire upstream | Unblocks |
|----------------|----------|
| Tilemap + `TilemapCollider` snapshot handlers | 2D levels |
| `BoxCollider2D`, `Rigidbody2D`, `CircleCollider2D` | 2D physics scenes |
| `UiCanvas` (minimal) | UI-heavy scenes |
| Material + terrain handlers | 3D levels |

Studio: `LoadSceneAsync` / `SaveSceneAsync` → host → `SceneSerializer`.

**Success:** Open sample 2D platformer scene, edit transform, save, reload — identical document.

---

### Phase A4 — Editor operations API (~4 weeks, Studio M2–M3)

**Goal:** Pick, gizmo, undo-friendly mutations from C#.

Extend host C API (backed by extracted C++ services from `SceneEditor3DDemo`):

```c
afirestudio_host_viewport_pick(host, screen_x, screen_y, out_entity_id);
afirestudio_host_gizmo_begin_translate(host, entity_id);
afirestudio_host_gizmo_drag(host, screen_x, screen_y);
afirestudio_host_gizmo_end(host);
afirestudio_host_set_camera2d(host, center_x, center_y, zoom);      // 2D
afirestudio_host_set_fly_camera(host, pos, yaw, pitch);             // 3D
```

Managed:

```csharp
public interface IEditorViewport
{
    void SetRect(ViewportRect rect);           // forwards scissor
    PickResult? Pick(int x, int y);
    void PanZoom2D(float dx, float dy, float zoomDelta);
    void FlyCamera3D(FlyCameraInput input);
    GizmoMode ActiveGizmo { get; set; }
}
```

Studio: LightMediator commands (`MoveEntityCommand`, `PickEntityCommand`) call `IEditorViewport`.

---

### Phase A5 — Game scripting API (post-M3, optional for editor ship)

Restore `Afire.Scripting` SDK for **PIE / export**, separate from editor API:

- `AfireScriptHost` for shipped games
- `IGame` / `GameComponent` mirrors in C#
- Editor attaches scripts as components; build runs `dotnet publish`

Not required for viewport or inspector v1.

---

### C# API coverage matrix (target by milestone)

| Milestone | Bindings | Afire.Editor | Host C API |
|-----------|----------|--------------|------------|
| **M1** | Core scene/world/entity | Load/save, hierarchy CRUD | `load/save`, hierarchy |
| **M2** | Cameras 2D/3D, pick structs | `IEditorViewport` | pick, gizmo, scissor |
| **M3** | All P0 components (~20 kinds) | `IComponentInspector` | component add/remove |
| **M4** | Tilemap, 2D physics | Tile paint commands | tilemap brush host ops |
| **M5** | Material, Animator, terrain | Material inspector | preview mesh in viewport |

---

## Track B — Vulkan viewport embedding in Avalonia

### Phase B0 — Platform spike (1–2 weeks, do first)

**Goal:** Prove one frame of Afire rendering inside an Avalonia panel on the primary OS (macOS).

Spike options (evaluate in order):

1. **Child `NSView` / `HWND` with Vulkan surface**  
   Avalonia `NativeControlHost` provides parent handle. Native host creates child surface; Afire renders with existing `VulkanRenderer`. Position/size synced on layout pass.

2. **Hidden GLFW window + child window reparenting**  
   Afire already uses GLFW; reparent via platform APIs. Less ideal long-term but fastest to validate MoltenVK path.

3. **Offscreen render + CPU readback → `WriteableBitmap`**  
   Only for thumbnails / fallback; **not** main viewport (too slow).

**Deliverable:** `docs/VIEWPORT_EMBED_SPIKE.md` with chosen approach per OS.

---

### Phase B1 — V0 embedded viewport (~3 weeks, Studio M2 entry)

**Architecture:**

```text
┌─ Avalonia MainWindow ─────────────────────────────┐
│  NativeControlHost ("SceneViewport")               │
│  ┌─ Child native view (Vulkan surface) ─────────┐ │
│  │  AfireStudio.NativeHost render thread          │ │
│  │    Engine::RunOneFrame()                       │ │
│  │    SceneRenderParams.worldViewportScissor*     │ │
│  └────────────────────────────────────────────────┘ │
└────────────────────────────────────────────────────┘
```

| Component | Responsibility |
|-----------|----------------|
| `SceneViewportControl` (Avalonia) | Measures panel rect in **physical pixels**, handles input focus |
| `ViewportLayoutBridge` | Converts DIP → pixel rect, handles resize debounce |
| Native host thread | `afirestudio_host_run_frame` at 60 Hz (or vsync) |
| `afirestudio_host_set_viewport_scissor` | Maps to `SceneRenderParams` (already in Afire) |

**Input routing:**

| Mode | Events |
|------|--------|
| **2D** | Pan (middle mouse / space+drag), zoom (wheel), pick (click) |
| **3D** | Fly camera (RMB + WASD), pick (click), gizmo drag |

Forward pointer events from Avalonia → host queue → Afire `IInput` shim.

**2D vs 3D camera:** `afirestudio_host_set_workspace_mode` switches:

- **2D:** orthographic `Camera2D` rig (pan/zoom)
- **3D:** `FlyCamera` + perspective `Camera` for scene submit

Same Vulkan pipeline; different `SceneRenderParams` fill path (Afire's 2D composite vs 3D forward passes).

---

### Phase B2 — V1 production viewport (~4 weeks)

| Feature | Implementation |
|---------|----------------|
| HiDPI | Scale rects by `RenderScaling` / `DesktopScaling` |
| Resize stability | Pause render during drag-resize; clamp min size |
| Focus / cursor capture | 3D fly mode captures pointer inside viewport |
| Multi-viewport (future) | Multiple scissor regions or multiple child surfaces |
| Physics/collider debug | `SceneRenderParams` debug draw flags (host toggles) |

**Success:** Docked panel resizes smoothly; 2D and 3D modes both render correctly; selection outline / gizmo visible.

---

### Phase B3 — V2 GPU texture compositing (optional, post-M2)

**Goal:** Render into Avalonia's visual tree without a child window (better docking, overlays, UI on top).

Afire upstream:

```cpp
// afire/render/core/AfireRenderTarget.hpp (new)
struct AfireRenderTargetDesc { uint32_t width, height; VkFormat format; };
AfireRenderTarget* afire_render_target_create(...);
VkImage afire_render_target_get_image(...);  // or platform handle
```

Platform interop:

| OS | Path |
|----|------|
| **macOS** | MoltenVK → `MTLTexture` → Avalonia Metal interop (research Avalonia 12 GPU APIs) |
| **Windows** | Vulkan → shared DXGI handle / D3D11 interop |
| **Linux** | Vulkan → DMA-BUF / Vulkan image import |

Use for: asset thumbnails, material preview sphere, eventually main viewport.

**Risk:** Highest on macOS; keep V0 child-window path as permanent fallback.

---

### Viewport milestone map

| Milestone | Viewport capability |
|-----------|---------------------|
| **M0** | Placeholder (current) |
| **M1** | Optional: headless render smoke test (no UI embed) |
| **M2** | **Live embedded viewport** — 2D pan/zoom + 3D fly + pick |
| **M3** | Gizmo drag, grid/snap overlay, selection highlight |
| **M4** | Tilemap brush overlay in 2D |
| **M5** | Material preview render target (V2 partial) |
| **M6** | PIE second viewport or play tab |

---

## Integrated timeline (both tracks)

```text
Weeks  1–2   A0  Restore bindings + AfireInterop build
       1–2   B0  Viewport embed spike (parallel)
Weeks  3–5   A1  Host C API + NativeHost links AfireEngine
       3–5   B1  V0 embedded viewport
Weeks  6–9   A2  Afire.Editor v1 + Studio session wiring
       6–9   B2  V1 viewport (DPI, input, 2D/3D cameras)
Weeks 10–13  A3  Serialization parity (2D tilemap + physics)
Weeks 14–17  A4  Pick + gizmo API (port SceneEditor3DDemo)
Weeks 18+    A5  PIE scripting (optional)
       18+   B3  GPU compositing (optional)
```

**M2 ("both viewports interactive")** lands around **week 9** if A1 + B1 complete on schedule.

---

## Shared engine extractions (Afire repo)

Pull these from `SceneEditor3DDemo` / `EditorApplication` into linkable libraries used by NativeHost:

| Module | Path suggestion | Used by |
|--------|-----------------|---------|
| `EditorPickService` | `afire_editor/EditorPickService.cpp` | 2D bounds + 3D raycast |
| `EditorGizmoTranslate` | `afire_editor/gizmo/` | 3D (2D XY variant) |
| `EditorCameraController2D` | `afire_editor/` | Orthographic pan/zoom |
| `EditorCameraController3D` | `afire_editor/` | Fly camera |
| Scene I/O | existing `SceneSerializer` | C# via host |

C++ `AfireEditor` and Afire Studio should **share** these; only UI shells differ.

---

## Risks and mitigations

| Risk | Mitigation |
|------|------------|
| MoltenVK + child window on macOS | B0 spike; fallback synced top-level window |
| Bindings drift | CI regenerate on `AfireInterop.h` diff |
| C# surface lags C++ (71 vs ~40 component kinds) | Tiered API: host JSON for read, interop for write |
| Avalonia input vs render thread races | Single-threaded command queue into host |
| Removing `scripting/` broke Studio | A0 is explicit restore of generator only |

---

## Recommended immediate next steps

1. **Afire:** Restore `scripting/bindings/` + `AfireInterop` CMake target (A0).
2. **Studio + Afire:** Run viewport embed spike on macOS (B0) — decide child-surface vs offscreen.
3. **Studio:** Link `AfireEngine` in `NativeHost`, implement `NativeAfireEngineSession` (A1).
4. **Afire:** Add tilemap + 2D physics serialization handlers (A3 prep).
5. **Afire:** Extract `EditorPickService` + translate gizmo from `SceneEditor3DDemo` (A4 prep).

---

## Related

- [ROADMAP.md](./ROADMAP.md) — product milestones M0–M6
- [GAP_ANALYSIS.md](./GAP_ANALYSIS.md) — dependency gaps (Afire, SastrugiUI, LightMediator)
- [ARCHITECTURE.md](./ARCHITECTURE.md) — layering and native host design
- Afire: `docs/AFIRE_EDITOR_PLAN.md`, `docs/SCENE_AND_RENDERING_GAPS.md`
