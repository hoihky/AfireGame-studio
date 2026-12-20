---
title: Development roadmap
order: 20
---

# Afire Studio — Features & Development Roadmap

A **C# Avalonia** game editor for **2D and 3D** games built on the [Afire](https://github.com/hoihky/AfireGame) engine. Editor UI uses [SastrugiUI](https://github.com/hoihky/SastrugiUI); application logic uses [LightMediator](https://github.com/hoihky/lightmediator) and [LightMapper](https://github.com/hoihky/lightmapper). Afire runs as a **native shared library** (`AfireEngine` + `AfireInterop`) hosted by `AfireStudio.NativeHost`.

**Status:** Draft for review and approval.

> **Naming:** This product is **Afire Studio** (managed Avalonia editor). Afire's in-engine C++ executable remains **AfireEditor** — complementary, not replaced.

> **Critical path:** The two engine gaps blocking Studio — **C# API** and **Vulkan viewport embedding** — are detailed in [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md) (Tracks A & B).

---

## 1. Product vision

| Goal | Description |
|------|-------------|
| **Unified authoring** | One editor for 2D platformers, top-down games, and 3D action/FPS — switch workspace mode without changing tools. |
| **Afire-native** | Scenes map directly to Afire ECS (`GameWorld`, sprites, tilemaps, meshes, lights, physics, animation). |
| **Professional workflow** | Docked panels, undo/redo, PIE, asset pipeline — comparable to Godot 4 / Unity entry workflow. |
| **Scripting-ready** | Game logic in C# (`Afire.Scripting`) or C++; editor orchestrates build + play-in-editor. |

### Non-goals (v1)

- Node-based shader / material graphs.
- Visual scripting.
- Full parity with Unity/Unreal toolchains on day one.
- Replacing Afire's lightweight C++ `AfireEditor` (can share patterns, not code).

---

## 2. Architecture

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
│  AfireStudio.NativeHost.dylib → AfireEngine.dylib                    │
└──────────────────────────────────────────────────────────────────────┘
```

### Workspace modes

| Mode | Default camera | Primary tools | Typical components |
|------|----------------|---------------|-------------------|
| **2D** | `Camera2D` | Tile brush, sprite pick, 2D gizmo | Sprite, Tilemap, Rigidbody2D, SpriteAnimator |
| **3D** | Fly camera / `Camera` | Ray pick, translate gizmo | Mesh, Material, lights, Rigidbody3D, Animator |

Mode switches: viewport controller, add-component menu filter, gizmo behavior, new-scene template. **Same** project file, hierarchy, undo stack, and asset browser.

---

## 3. Feature catalog

### 3.1 Project & assets (shared)

| ID | Feature | Priority |
|----|---------|----------|
| PRJ-01 | New / open / save `project.afire` | P0 |
| PRJ-02 | Asset browser with thumbnails | P0 |
| PRJ-03 | Import: PNG, glTF/OBJ, WAV, TMX, Aseprite JSON | P1 |
| PRJ-04 | GUID references + `.afirescene` / `.afiremat` assets | P1 |
| PRJ-05 | Export game build (C# + `AfireScriptHost`) | P2 |

### 3.2 Scene hierarchy (shared)

| ID | Feature | Priority |
|----|---------|----------|
| HIE-01 | Entity tree ↔ `GameWorld` CRUD | P0 |
| HIE-02 | Multi-select, duplicate, reparent | P0 |
| HIE-03 | Search by name / component | P1 |
| HIE-04 | Prefabs (`.afireprefab`) | P1 |

### 3.3 Viewport — shared shell

| ID | Feature | Priority |
|----|---------|----------|
| VP-01 | Embedded viewport (native host + scissor) | P0 |
| VP-02 | Workspace toggle **2D / 3D** | P0 |
| VP-03 | Selection sync ↔ hierarchy | P0 |
| VP-04 | Grid + snap (2D cells / 3D units) | P0 |
| VP-05 | Play-in-editor tab | P1 |
| VP-06 | Physics / collider debug draw | P1 |

### 3.4 Viewport — 2D tools

| ID | Feature | Priority |
|----|---------|----------|
| VP2D-01 | Camera2D pan, zoom, pixel-perfect | P0 |
| VP2D-02 | Sprite / tile pick | P0 |
| VP2D-03 | Move gizmo (2D XY) | P0 |
| VP2D-04 | Tilemap paint / erase / fill | P1 |
| VP2D-05 | Y-sort / layer overlay preview | P1 |

### 3.5 Viewport — 3D tools

| ID | Feature | Priority |
|----|---------|----------|
| VP3D-01 | Fly camera (WASD + mouse look) | P0 |
| VP3D-02 | Mesh ray pick (`Scene::RaycastPick`) | P0 |
| VP3D-03 | Translate gizmo (port from `SceneEditor3DDemo`) | P0 |
| VP3D-04 | Rotate / scale gizmos | P1 |
| VP3D-05 | Light / camera preview helpers | P1 |

### 3.6 Inspector — 2D components

| ID | Components | Priority |
|----|------------|----------|
| INS2D-01 | Transform, Sprite, Camera2D | P0 |
| INS2D-02 | Box/CircleCollider2D, Rigidbody2D, layers | P0 |
| INS2D-03 | SpriteAnimator, Sprite2DCharacterAnimFsm | P1 |
| INS2D-04 | Tilemap, TilemapCollider, autotile | P1 |
| INS2D-05 | SpriteLighting2D, SortingGroup | P1 |

### 3.7 Inspector — 3D components

| ID | Components | Priority |
|----|------------|----------|
| INS3D-01 | Transform, Mesh, Material | P0 |
| INS3D-02 | Directional / Point / Spot lights | P0 |
| INS3D-03 | Camera, Camera rig | P1 |
| INS3D-04 | Rigidbody3D, colliders, PhysicsMaterial3D | P1 |
| INS3D-05 | SkinnedMesh, Animator | P1 |
| INS3D-06 | Terrain, ParticleEmitter, Sky | P2 |

### 3.8 Animation & materials

| ID | Feature | Priority |
|----|---------|----------|
| ANM-01 | 2D sprite clip scrubber (`VideoTimeline` / SastrugiUI) | P1 |
| ANM-02 | 3D skeletal timeline (depends on ANIMATION_3D roadmap) | P2 |
| MAT-01 | Material inspector (PBR channels, texture slots) | P1 |
| MAT-02 | Lit preview sphere / mesh | P1 |

### 3.9 Scripting & PIE

| ID | Feature | Priority |
|----|---------|----------|
| SCR-01 | `dotnet build` console | P1 |
| SCR-02 | Attach C# script component | P1 |
| PIE-01 | Play / stop with world snapshot | P1 |

### 3.10 Editor UX

| ID | Feature | Priority |
|----|---------|----------|
| UX-01 | Dock layout persistence | P0 |
| UX-02 | Undo / redo (LightMediator middleware) | P0 |
| UX-03 | Shortcuts: Save, Undo, Play, Focus viewport | P0 |
| UX-04 | New project wizard: Empty / 2D / 3D templates | P1 |

---

## 4. Development roadmap

### Phase 0 — Foundation (weeks 1–3) ✓ in progress

- AfireStudio solution, SastrugiUI shell, LightMediator + LightMapper wired
- **2D / 3D workspace toggle** (UI + stub hierarchy)
- Native host C ABI stub

### Phase 1 — Project & scene I/O (weeks 4–7)

- `project.afire` + templates (2D platformer, 3D empty + sun)
- Load/save `afire_scene_v4` via C# bindings
- Project browser panel

### Phase 2 — Viewport core (weeks 8–14)

- Native host thread + `worldViewportScissor`
- **2D:** Camera2D controls, sprite pick
- **3D:** Fly camera, mesh pick, translate gizmo (port `SceneEditor3DDemo`)
- Mode-specific toolbar

### Phase 3 — Inspector & hierarchy (weeks 15–19)

- Typed property grid (per-component templates)
- Add/remove component (filtered by workspace mode)
- Undo stack

### Phase 4 — 2D content tools (weeks 20–25)

- Tilemap palette + layers
- TMX import UI
- 2D physics debug overlay

### Phase 5 — 3D content tools (weeks 26–31)

- Material editor panel
- 3D physics collider authoring
- Skinned mesh + animation scrubber (when Afire animation API ready)

### Phase 6 — PIE, scripting, ship (weeks 32–38)

- Play mode, `dotnet build`, export pipeline
- User guide + CI scene round-trip

---

## 5. Milestones

| Milestone | Outcome |
|-----------|---------|
| **M0** | Shell + 2D/3D mode switch |
| **M1** | Project open/save |
| **M2** | Both viewports interactive |
| **M3** | Full inspector + undo |
| **M4** | 2D tilemaps |
| **M5** | 3D materials + animation basics |
| **M6** | PIE + export |

---

## 6. Comparison matrix

| Feature | Godot 4 | Unity | Afire Studio (target) |
|---------|---------|-------|------------------------|
| 2D + 3D in one editor | Yes | Yes | **Yes** |
| Tilemap editor | Yes | Yes | M4 |
| 3D gizmos | Yes | Yes | M2–M3 |
| Visual scripting | Yes | Bolt | No (v1) |
| C# gameplay | No | Yes | Yes (Afire.Scripting) |
| Material graph | Yes | Shader Graph | Inspector-only v1 |

---

## 7. Approval checklist

- [ ] 2D + 3D scope and milestone ordering approved
- [ ] **Afire Studio** product name approved (vs. folder rename from `afire-2deditor`)
- [ ] `project.afire` format approved
- [ ] Avalonia + native viewport approach accepted for v1
- [ ] Relationship to Afire C++ `AfireEditor` documented (complementary)

---

## Related

- [GAP_ANALYSIS.md](./GAP_ANALYSIS.md)
- [ROADMAP_CSHARP_AND_VIEWPORT.md](./ROADMAP_CSHARP_AND_VIEWPORT.md) — C# API + Vulkan viewport phased plan
- [ARCHITECTURE.md](architecture.md)
