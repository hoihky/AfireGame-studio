# Afire Studio documentation

**Start here:** [index.html](./index.html) — product overview, architecture, quick start, and links to detailed docs.

## HTML pages

| Document | Description |
|----------|-------------|
| [index.html](./index.html) | Product introduction (portfolio layout) |
| [architecture.html](./architecture.html) | Solution layout, workspace mode, native host API |
| [roadmap.html](./roadmap.html) | Feature catalog and phased development plan |
| [gap-analysis.html](./gap-analysis.html) | Gaps in Afire, SastrugiUI, LightMapper, LightMediator |

## Source layout

| Path | Purpose |
|------|---------|
| `pages/*.md` | Markdown sources for MDWeb |
| `theme/` | MDWeb layout template, `portfolio.css` (home), and `site.css` (topic pages) |
| `build-docs.sh` | Regenerate HTML with [MDWeb](https://github.com/hoihky/MDWeb) |

## Regenerate

Clone [MDWeb](https://github.com/hoihky/MDWeb) as a sibling repo (`../MDWeb`), then:

```bash
./docs/build-docs.sh
```

Markdown sources in `pages/` are generated from the root `*.md` files where noted; edit `pages/` or the root docs and re-run the build script.
