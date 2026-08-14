using SparkStudio.Contracts.Editor;

namespace SparkStudio.Engine;

/// <summary>UI-only session when Spark native libraries are not present.</summary>
public sealed class NullSparkEngineSession : ISparkEngineSession
{
    public EditorWorkspaceMode WorkspaceMode { get; private set; } = EditorWorkspaceMode.ThreeD;

    public SparkEngineConnectionState State { get; private set; } = SparkEngineConnectionState.Disconnected;

    public string StatusMessage { get; private set; } =
        "Spark engine not connected. Build Spark as a shared library and sync scripting/bindings from the Spark repo.";

    public Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        State = SparkEngineConnectionState.Failed;
        StatusMessage =
            "Native host unavailable. See docs/GAP_ANALYSIS.md — sync spark/scripting and build SparkStudio.NativeHost.";
        return Task.CompletedTask;
    }

    public Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        State = SparkEngineConnectionState.Disconnected;
        return Task.CompletedTask;
    }

    public Task SetViewportRectAsync(SparkViewportRect rect, CancellationToken cancellationToken = default) =>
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
