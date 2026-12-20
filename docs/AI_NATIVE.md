# AI-native authoring (pointer)

Afire Studio will host the primary **Agent** UI (prompt → generate → Accept/Reject), but the **canonical design and progress** live in the engine repo:

| Doc | Location |
|-----|----------|
| Architecture | [`../afire/docs/AFIRE_AGENT_ARCHITECTURE.md`](../../afire/docs/AFIRE_AGENT_ARCHITECTURE.md) |
| Phased plan | [`../afire/docs/AFIRE_AI_NATIVE_PLAN.md`](../../afire/docs/AFIRE_AI_NATIVE_PLAN.md) |
| Progress | [`../afire/docs/AFIRE_AI_NATIVE_PROGRESS.md`](../../afire/docs/AFIRE_AI_NATIVE_PROGRESS.md) |

(If this checkout is not a sibling of `afire`, open the same files under your engine clone’s `docs/`.)

## Studio role

- Docked Agent pane via **SastrugiUI** `SastrugiDockManager` (Hierarchy / Viewport / Inspector / Agent).
- Calls shared **AfireAgent** via `afirestudio_host_*` (not game `AfireInterop`).
- Host ABI: `afirestudio_host_agent_submit` / `_poll` / `_accept` / `_reject` (opaque job id + modality + prompt).
- Until engine Agent is linked, NativeHost keeps an **in-process stub** that records jobs in memory and advances Queued → Running → PreviewReady so Studio UI compiles and exercises Accept/Reject. Full bake/LLM link lands with Phase E engine work.
- Local llama.cpp (`http://localhost:9931`) is the default LLM; cloud is selectable.

## Not required for games

Developers can ship complete games with **C++ `AfireEngine`** or **C# ScriptHost** alone — Studio and Agent are optional accelerators.
