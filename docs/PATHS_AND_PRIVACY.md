# Paths and privacy (contributors)

## Do not commit

| Artifact | Why |
|----------|-----|
| `native/build/`, `cmake-build-*/` | CMake outputs embed **absolute paths** to this machine |
| `**/bin/`, `**/obj/` | MSBuild / NuGet files contain **home directory** paths |
| `.idea/`, `*.DotSettings.user`, `*.user` | IDE local state (often absolute paths) |
| `.env`, keys, `credentials.json` | Secrets |

All of the above are listed in **`.gitignore`**.

## Sibling checkouts

Use sibling directories next to this repo (or env overrides) — never hardcode a developer home path in commits:

| Path / env | Role |
|------------|------|
| `../afire` or `AFIRE_ENGINE_ROOT` | Afire C++ engine |
| `../afire-sharp` | `Afire.Bindings` / interop (optional for stub build) |
| `../SastrugiUI`, `../lightmapper`, `../lightmediator` | UI / mediator / mapper |

## Before pushing

```bash
./tools/check-paths-privacy.sh
git status   # ensure no native/build/, bin/, obj/
```

Optional manual scan:

```bash
git grep -E '/Users/|/home/|\\\\Users\\\\' -- ':!native/build' ':!**/obj/**' ':!**/bin/**'
```
