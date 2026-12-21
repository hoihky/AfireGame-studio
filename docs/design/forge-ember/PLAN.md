---
name: Studio look feel
overview: Add a Studio-oriented ForgeEmber theme preset in SastrugiUI, polish control chrome for IDE density, then migrate Afire Studio off legacy sky classes onto that preset—without replacing ContentFirstDark for other apps.
todos: []
isProject: false
---

# ForgeEmber look & feel plan (for confirmation)

## Defaults locked for this plan

- **Scope:** New **ForgeEmber** preset in SastrugiUI; ContentFirstDark remains default for Demo/LOB. Afire Studio opts in.
- **Accent:** **Ember `#FF6A3D`** as the single primary accent (selection, focus, primary CTA). Cyan may appear later only as semantic “engine/live” status—not chrome accent.
- **Geometry:** Studio controls use **6–10px** radii (not full pills). Pills reserved for chips/tags only.
- **Surfaces:** Neutral charcoal stack aligned with Afire architecture deck (`#0E0E10` / `#1A1A1F` / `#24242C`), not violet Aurora.

If you disagree with any default, say so before implementation.

---

## Goals

- Make Afire Studio feel like a **game-engine IDE** (quiet chrome, dense inspectors, viewport-first)—not a music/consumer dark app.
- Polish **existing** Sastrugi controls under ForgeEmber so buttons, fields, dock, tree, property grid, menus look coherent.
- Stop Studio from using legacy **`sky` / `Sky*Brush`** wiring.
- Do **not** copy VS Code / Godot / Blender layouts; borrow principles only (restraint, density, one accent).

## Non-goals (this program)

- Full asset-thumbnail browser or complete gizmo math (later slice).
- Replacing FluentTheme entirely (keep Avalonia Fluent as base; ForgeEmber overrides on top).
- Light-theme Studio polish (dark-first).
- Rewriting ContentFirstDark / Spotify-derived DESIGN.md as the Studio source of truth.

---

## Visual system (ForgeEmber)

```mermaid
flowchart TB
  subgraph tokens [Design tokens]
    Palette[ForgeEmber palette]
    Radius[Radius 6-10px]
    Density[Compact density]
    Type[Inter 12-14px tool UI]
  end
  subgraph preset [SastrugiUI preset]
    ForgeEmber[ForgeEmber Styles]
  end
  subgraph studio [Afire Studio]
    AppAxaml[App.axaml Apply ForgeEmber]
    Chrome[Title Command Status]
    Panels[Dock Tree Inspector]
  end
  Palette --> ForgeEmber
  Radius --> ForgeEmber
  Density --> ForgeEmber
  Type --> ForgeEmber
  ForgeEmber --> AppAxaml
  AppAxaml --> Chrome
  AppAxaml --> Panels
```

| Token | Value |
|-------|--------|
| Background | `#0E0E10` |
| Surface | `#1A1A1F` |
| Elevated / card | `#24242C` / `#2C2C36` |
| Text primary / muted | `#FAFAF8` / `#B8B0A8` |
| Border / strong | `#3A3A44` / `#4A4A54` |
| Accent / pressed / on-accent | `#FF6A3D` / `#E85A30` / `#FFFFFF` |
| Danger / warning / info | keep semantic roles; desaturate vs current pink/cyan neon |
| Focus ring | ember at ~60% opacity |
| Radius button/field/tab | 8px (token); chip 9999 optional |
| Density | Compact: field min-height ~28–32; button ~28–32; inspector row ~24–28 |

Motion: 120–160ms ease on hover/press; no glow stacks.

---

## Phase 0 — Audit & contracts (SastrugiUI)

- Inventory token keys used by Studio today (`Sky*` aliases vs `Sastrugi*`) in [SastrugiLegacyBrushAliases.axaml](SastrugiUI/src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/SastrugiLegacyBrushAliases.axaml).
- Document ForgeEmber as a **preset** parallel to ContentFirstDark (same pattern as [ContentFirstDark.axaml](SastrugiUI/src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ContentFirstDark/ContentFirstDark.axaml)).
- Add `SastrugiThemeUris` / apply API path so Studio can select preset without hardcoding fragile URIs (extend existing [SastrugiTheme.Apply](SastrugiUI) / theme options if needed).

**Exit:** Named preset URI + token table checked into SastrugiUI docs (short `ForgeEmber.md`).

---

## Phase 1 — ForgeEmber palette + density tokens

**Repo:** SastrugiUI

- Add `Themes/SastrugiDark/Presets/ForgeEmber/`:
  - `ForgeEmberPalette.axaml` (colors above)
  - `ForgeEmber.axaml` (preset shell merging resources + style includes)
  - Density overrides (compact) for button/field/nav paddings
  - Radius tokens: `SastrugiRadiusControl=8`, keep `SastrugiRadiusFull` only for chips/play if needed
- Wire preset into theme discovery the same way ContentFirstDark is included (preset selector or explicit StyleInclude).

**Exit:** Demo can switch to ForgeEmber; palette visibly charcoal + ember, no violet surfaces.

---

## Phase 2 — Polish primitives under ForgeEmber

Restyle (ForgeEmber style layer, not breaking ContentFirstDark):

| Control | Changes |
|---------|---------|
| Button | 8px radius; variants: default / primary / ghost / icon-only / toggle; drop uppercase letter-spacing for tool buttons |
| TextBox / Search / Password | Flatter; 1px border; ember caret + focus ring |
| ComboBox / CheckBox / Radio / Slider / Toggle | Match density + focus; quieter borders |
| ScrollBar | Thin, low-contrast thumb |
| TabItem / ListBox item | Selected = elevated + ember underline or left rail (not heavy violet fill) |

Primary files today: [SastrugiPreset.Primitives.axaml](SastrugiUI/src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ContentFirstDark/SastrugiPreset.Primitives.axaml) — **fork ForgeEmber equivalents** rather than mutating ContentFirstDark in place.

**Exit:** Demo Primitives page under ForgeEmber looks IDE-like; ContentFirstDark unchanged.

---

## Phase 3 — Professional / Studio chrome controls

Polish under ForgeEmber:

- **Dock** ([Professional.Styles.axaml](SastrugiUI/src/SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Controls/Professional.Styles.axaml)): quieter strips; selected tab ember cue; hairline splits; float titlebar matches elevated surface
- **Document well**: active document clearer than tool panes
- **Property grid**: denser rows, tighter label/value columns, gridlines optional/subtle
- **Virtual tree**: indent guides optional; selection/hover match list tokens
- **Color picker**: hex field + swatch aligned with new fields
- **Menus / command palette**: sharper elevation, compact items

**Exit:** Professional demo + dock sample match ForgeEmber.

---

## Phase 4 — Afire Studio migration

**Repo:** afire-studio

1. [App.axaml](afire-studio/src/AfireStudio/App.axaml): apply ForgeEmber; set accent to ember (remove cyan `#4FC3F7` override or set ember).
2. [MainWindow.axaml](afire-studio/src/AfireStudio/MainWindow.axaml): replace `Classes="sky"` → `sastrugi` (+ variants); replace `Sky*Brush` → `Sastrugi*Brush`.
3. Rebuild chrome with Sastrugi pieces where cheap:
   - Top: title + workspace toggles as **ghost/toggle** buttons
   - Bottom: `SastrugiStatusBar` (or styled equivalent)
4. Panels ([Inspector](afire-studio/src/AfireStudio/Views/Panels/InspectorPanelView.axaml), Hierarchy, Agent, Viewport): pane header style (caption + optional icon), secondary text tokens.
5. Update [GAP_ANALYSIS.md](afire-studio/docs/GAP_ANALYSIS.md): mark dock/property-grid present; add “visual polish / ForgeEmber” as current work; remove outdated Sky* names.

**Exit:** Studio launches on ForgeEmber; no `sky` classes in Studio XAML.

---

## Phase 5 — Studio-specific control gaps (still look/feel)

After chrome is right, add thin Studio affordances (still themed via ForgeEmber):

1. **Icon toolbar strip** control or styled `StackPanel` pattern for gizmo/mode toggles (select / move / 2D|3D)—visual only if engine hooks lag.
2. **Property row templates** for common types (bool, float, enum, color) using polished editors.
3. **Hierarchy row** icon + label pattern.

Defer: full asset thumbnail browser, deep gizmo UX (separate feature plan).

---

## Phase 6 — Validation

- Side-by-side: ContentFirstDark vs ForgeEmber in SastrugiUI.Demo
- Studio smoke: dock drag, tabs, buttons, focus rings, high-contrast check optional
- No absolute home paths / secrets in new docs
- Screenshot pass: MainWindow, Inspector, Hierarchy, Agent pane

---

## Delivery order (suggested PRs)

1. SastrugiUI: ForgeEmber palette + preset shell  
2. SastrugiUI: primitives polish  
3. SastrugiUI: professional/dock/tree/property grid polish  
4. afire-studio: theme apply + sky→sastrugi migration + chrome  
5. afire-studio: toolbar/inspector density + GAP_ANALYSIS update  

---

## Success criteria

- Studio reads as **one brand** (charcoal + ember), not purple+cyan conflict  
- Controls feel **dense and tool-like**, not consumer pills  
- ContentFirstDark demos **unchanged**  
- Designers/devs can switch presets via documented URI/API  
