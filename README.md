# Spark Studio

A **C# Avalonia** game editor for **2D and 3D** games using the [Spark](https://github.com/hoihky/spark) engine.

- **UI:** [SkyUI](https://github.com/hoihky/skyui) (Avalonia 12)
- **App logic:** [LightMediator](https://github.com/hoihky/lightmediator) + [LightMapper](https://github.com/hoihky/lightmapper)
- **Runtime:** Spark `SparkEngine` shared library via `SparkStudio.NativeHost`

> Distinct from Spark's in-engine C++ **SparkEditor** — Spark Studio is the cross-platform managed authoring product.

## Documentation

| Document | Description |
|----------|-------------|
| [docs/index.html](docs/index.html) | **Product introduction** (HTML) |
| [docs/ROADMAP.md](docs/ROADMAP.md) | **2D + 3D** feature catalog and phased plan |
| [docs/GAP_ANALYSIS.md](docs/GAP_ANALYSIS.md) | Gaps in Spark, SkyUI, LightMapper, LightMediator |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Solution layout and workspace mode |

Regenerate HTML docs: `./docs/build-docs.sh` (requires sibling [MDWeb](https://github.com/hoihky/MDWeb) repo).

## Prerequisites

- .NET 10 SDK
- CMake 3.28+ (`brew install cmake` on macOS)
- Sibling repos: `../spark`, `../skyui`, `../lightmapper`, `../lightmediator`

## Build and run

```bash
dotnet build SparkStudio.sln
dotnet run --project src/SparkStudio/SparkStudio.csproj
```

Use **2D / 3D** toolbar buttons to switch workspace mode (demo hierarchy changes). **Open sample project** creates a temp `project.spark`.

## Native host

```bash
./build-native-host.sh
```

This builds `native/build/SparkStudio.NativeHost.dylib` (stub until SparkEngine is linked). The app copies it to output when present.

## Spark as DLL

```bash
cd ../spark
cmake -B build-shared -DSPARK_BUILD_ENGINE_SHARED=ON -DSPARK_BUILD_ENGINE_DEMOS=OFF
cmake --build build-shared --target SparkEngine
```

Sync C# bindings when `spark/scripting/` is available:

```bash
./tools/generate-csharp-bindings.sh
```

## License

MIT (editor code). Dependencies follow their own licenses.
