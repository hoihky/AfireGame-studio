using AfireStudio.Contracts.Editor;

namespace AfireStudio.Engine;

/// <summary>UI-only session when Afire native libraries are not present.</summary>
public sealed class NullAfireEngineSession : IAfireEngineSession
{
    public EditorWorkspaceMode WorkspaceMode { get; private set; } = EditorWorkspaceMode.ThreeD;

    public AfireEngineConnectionState State { get; private set; } = AfireEngineConnectionState.Disconnected;

    public string StatusMessage { get; private set; } =
        "Afire engine not connected. Build Afire as a shared library and sync scripting/bindings from the Afire repo.";

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        State = AfireEngineConnectionState.Failed;
        StatusMessage =
            "Native host unavailable. See docs/GAP_ANALYSIS.md — build AfireStudio.NativeHost (./build-native-host.sh).";
        return Task.CompletedTask;
    }

    public Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        State = AfireEngineConnectionState.Disconnected;
        return Task.CompletedTask;
    }

    public Task SetViewportRectAsync(AfireViewportRect rect, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task SetWorkspaceModeAsync(EditorWorkspaceMode mode, CancellationToken cancellationToken = default)
    {
        WorkspaceMode = mode;
        return Task.CompletedTask;
    }

    public IReadOnlyList<EngineHierarchyNode> GetHierarchySnapshot() =>
        WorkspaceMode == EditorWorkspaceMode.TwoD
            ?
            [
                new EngineHierarchyNode("demo-root", null, "Main", ["Transform", "Camera2D"]),
                new EngineHierarchyNode("demo-sprite", "demo-root", "Player", ["Transform", "Sprite", "Rigidbody2D"]),
            ]
            :
            [
                new EngineHierarchyNode("demo-root", null, "Scene", ["Transform"]),
                new EngineHierarchyNode("demo-sun", "demo-root", "Sun", ["Transform", "DirectionalLight"]),
                new EngineHierarchyNode("demo-cube", "demo-root", "Cube", ["Transform", "Mesh", "Material"]),
            ];

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
