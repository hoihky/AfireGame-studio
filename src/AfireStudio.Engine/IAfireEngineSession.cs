using AfireStudio.Contracts.Editor;

namespace AfireStudio.Engine;

public enum AfireEngineConnectionState
{
    Disconnected,
    Connecting,
    Connected,
    Failed,
}

public sealed record AfireViewportRect(int X, int Y, int Width, int Height);

public interface IAfireEngineSession : IAsyncDisposable
{
    AfireEngineConnectionState State { get; }

    string StatusMessage { get; }

    EditorWorkspaceMode WorkspaceMode { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task SetViewportRectAsync(AfireViewportRect rect, CancellationToken cancellationToken = default);

    Task SetWorkspaceModeAsync(EditorWorkspaceMode mode, CancellationToken cancellationToken = default);

    IReadOnlyList<EngineHierarchyNode> GetHierarchySnapshot();
}

public sealed record EngineHierarchyNode(
    string Id,
    string? ParentId,
    string Name,
    IReadOnlyList<string> ComponentTypeNames);
