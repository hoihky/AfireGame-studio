# Spark Studio

A **C# Avalonia** game editor for **2D and 3D** games using the [Spark](https://github.com/hoihky/spark) engine.

- **UI:** [SkyUI](https://github.com/hoihky/skyui) (Avalonia 12)
- **App logic:** [LightMediator](https://github.com/hoihky/lightmediator) + [LightMapper](https://github.com/hoihky/lightmapper)
- **Runtime:** Spark `SparkEngine` shared library via `SparkStudio.NativeHost`

> Distinct from Spark's in-engine C++ **SparkEditor** — Spark Studio is the cross-platform managed authoring product.

## Documentation

| Document | Description |
|----------|-------------|
| [docs/ROADMAP.md](docs/ROADMAP.md) | **2D + 3D** feature catalog and phased plan |
| [docs/GAP_ANALYSIS.md](docs/GAP_ANALYSIS.md) | Gaps in Spark, SkyUI, LightMapper, LightMediator |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Solution layout and workspace mode |

## Prerequisites

- .NET 10 SDK
- Sibling repos: `../spark`, `../skyui`, `../lightmapper`, `../lightmediator`

## Build and run

```bash
dotnet build SparkStudio.sln
dotnet run --project src/SparkStudio/SparkStudio.csproj
```

Use **2D / 3D** toolbar buttons to switch workspace mode (demo hierarchy changes). **Open sample project** creates a temp `project.spark`.

## Native host (stub)

```bash
cmake -S native -B native/build -DSPARK_ROOT=../spark
cmake --build native/build
```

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
