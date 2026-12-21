# ForgeEmber preset

Studio / IDE chrome preset for SastrugiUI. **ContentFirstDark** remains the default public brand theme.

## Include

```xml
<StyleInclude Source="avares://SastrugiUI.Themes.Sastrugi/Themes/SastrugiDark/Presets/ForgeEmber/ForgeEmber.axaml" />
```

Constants: `SastrugiPresetUris.ForgeEmber`, `SastrugiThemeUris.ForgeEmber`, `SastrugiPresetIds.ForgeEmber`.

## Tokens

| Slot | Value |
|------|--------|
| Background / Surface / Elevated | `#0E0E10` / `#1A1A1F` / `#24242C` |
| Accent / pressed | `#FF6A3D` / `#E85A30` |
| Control radius | 8px (standard); chips may use pill |
| Density | Compact IDE (button/field ~28px) |

## Files

- `ForgeEmberPalette.axaml` — colors
- `ForgeEmber.Tokens.axaml` / `ForgeEmber.Density.axaml` — geometry + spacing
- `ForgeEmber.Primitives.axaml` / `ForgeEmber.Professional.axaml` — control chrome
- Mockups + plan: this folder (`PLAN.md`, `*.jpg`)
