using SparkStudio.Contracts.Editor;

namespace SparkStudio.Engine;

public enum SparkEngineConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Failed,
}

public sealed record SparkViewportRect(int X, int Y, int Width, int Height);

public interface ISparkEngineSession : IAsyncDisposable
{
    SparkEngineConnectionState State { get; }

    string StatusMessage { get; }

    EditorWorkspaceMode WorkspaceMode { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task SetViewportRectAsync(SparkViewportRect rect, CancellationToken cancellationToken = default);

    Task SetWorkspaceModeAsync(EditorWorkspaceMode mode, CancellationToken cancellationToken = default);

    IReadOnlyList<EngineHierarchyNode> GetHierarchySnapshot();
}

public sealed record EngineHierarchyNode(
    string Id,
    string? ParentId,
    string Name,
    IReadOnlyList<string> ComponentTypeNames);
