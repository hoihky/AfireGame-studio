using AfireStudio.Contracts.Agent;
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

public sealed record AgentSubmitResult(bool Success, string? JobId, string Message);

public sealed record AgentPollResult(bool Success, AgentJobStatus Status, string Message);

public sealed record AgentDecisionSessionResult(bool Success, AgentJobStatus Status, string Message);

public interface IAfireEngineSession : IAsyncDisposable
{
    AfireEngineConnectionState State { get; }

    string StatusMessage { get; }

    EditorWorkspaceMode WorkspaceMode { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task SetViewportRectAsync(AfireViewportRect rect, CancellationToken cancellationToken = default);

    Task SetWorkspaceModeAsync(EditorWorkspaceMode mode, CancellationToken cancellationToken = default);

    Task<AgentSubmitResult> SubmitAgentJobAsync(
        AgentModality modality,
        string prompt,
        CancellationToken cancellationToken = default);

    Task<AgentPollResult> PollAgentJobAsync(string jobId, CancellationToken cancellationToken = default);

    Task<AgentDecisionSessionResult> AcceptAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    Task<AgentDecisionSessionResult> RejectAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    IReadOnlyList<EngineHierarchyNode> GetHierarchySnapshot();
}

public sealed record EngineHierarchyNode(
    string Id,
    string? ParentId,
    string Name,
    IReadOnlyList<string> ComponentTypeNames);
