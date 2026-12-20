# Afire Studio

A **C# Avalonia** game editor for **2D and 3D** games using the [Afire](https://github.com/hoihky/AfireGame) engine.

- **UI:** [SastrugiUI](https://github.com/hoihky/SastrugiUI) (Avalonia 12)
- **App logic:** [LightMediator](https://github.com/hoihky/lightmediator) + [LightMapper](https://github.com/hoihky/lightmapper)
- **Runtime:** Afire `AfireEngine` shared library via `AfireStudio.NativeHost`

> Distinct from Afire's in-engine C++ **AfireEditor** — Afire Studio is the cross-platform managed authoring product.

## Documentation

| Document | Description |
|----------|-------------|
| [docs/index.html](docs/index.html) | **Product introduction** (HTML) |
| [docs/ROADMAP.md](docs/ROADMAP.md) | **2D + 3D** feature catalog and phased plan |
| [docs/GAP_ANALYSIS.md](docs/GAP_ANALYSIS.md) | Gaps in Afire, SastrugiUI, LightMapper, LightMediator |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Solution layout and workspace mode |
| [docs/AI_NATIVE.md](docs/AI_NATIVE.md) | Pointer to engine AI-native plan + progress |

Regenerate HTML docs: `./docs/build-docs.sh` (requires sibling [MDWeb](https://github.com/hoihky/MDWeb) repo).

## Prerequisites

- .NET 10 SDK
- CMake 3.28+ (`brew install cmake` on macOS)
- Sibling repos: `../afire`, `../afire-sharp` (optional `Afire.Bindings`), `../SastrugiUI`, `../lightmapper`, `../lightmediator`
- Before push: `./tools/check-paths-privacy.sh` (see [docs/PATHS_AND_PRIVACY.md](docs/PATHS_AND_PRIVACY.md))

## Build and run

```bash
dotnet build AfireStudio.sln
dotnet run --project src/AfireStudio/AfireStudio.csproj
```

Use **2D / 3D** toolbar buttons to switch workspace mode (demo hierarchy changes). **Open sample project** creates a temp `project.afire`.

## Native host

```bash
./build-native-host.sh
```

This builds `native/build/AfireStudio.NativeHost.dylib` (stub until AfireEngine is linked). The app copies it to output when present.

## Afire as DLL

```bash
cd ../afire
cmake -B build-shared -DAFIRE_BUILD_ENGINE_SHARED=ON -DAFIRE_BUILD_ENGINE_DEMOS=OFF
cmake --build build-shared --target AfireEngine
```

Sync C# bindings when `afire-sharp/scripting/` is available:

```bash
./tools/generate-csharp-bindings.sh
```

## License

MIT (editor code). Dependencies follow their own licenses.
