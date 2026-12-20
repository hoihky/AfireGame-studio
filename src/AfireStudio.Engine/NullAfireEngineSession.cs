using System.Collections.Concurrent;
using AfireStudio.Contracts.Agent;
using AfireStudio.Contracts.Editor;

namespace AfireStudio.Engine;

/// <summary>UI-only session when Afire native libraries are not present.</summary>
public sealed class NullAfireEngineSession : IAfireEngineSession
{
    private readonly ConcurrentDictionary<string, AgentJobStatus> _jobs = new();
    private long _nextJob;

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

    public Task<AgentSubmitResult> SubmitAgentJobAsync(
        AgentModality modality,
        string prompt,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Task.FromResult(new AgentSubmitResult(false, null, "Prompt is required."));
        }

        var jobId = $"null-job-{Interlocked.Increment(ref _nextJob)}";
        _jobs[jobId] = AgentJobStatus.Queued;
        return Task.FromResult(
            new AgentSubmitResult(true, jobId, $"Stub queued {modality} job (native host offline)."));
    }

    public Task<AgentPollResult> PollAgentJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        if (!_jobs.TryGetValue(jobId, out var status))
        {
            return Task.FromResult(new AgentPollResult(false, AgentJobStatus.Unknown, "Unknown job."));
        }

        status = status switch
        {
            AgentJobStatus.Queued => AgentJobStatus.Running,
            AgentJobStatus.Running => AgentJobStatus.PreviewReady,
            _ => status,
        };
        _jobs[jobId] = status;
        return Task.FromResult(new AgentPollResult(true, status, $"Status: {status}"));
    }

    public Task<AgentDecisionSessionResult> AcceptAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        if (!_jobs.TryGetValue(jobId, out var status) || status != AgentJobStatus.PreviewReady)
        {
            return Task.FromResult(
                new AgentDecisionSessionResult(false, status, "Job is not preview-ready."));
        }

        _jobs[jobId] = AgentJobStatus.Accepted;
        return Task.FromResult(
            new AgentDecisionSessionResult(true, AgentJobStatus.Accepted, "Accepted (null session stub)."));
    }

    public Task<AgentDecisionSessionResult> RejectAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        if (!_jobs.ContainsKey(jobId))
        {
            return Task.FromResult(
                new AgentDecisionSessionResult(false, AgentJobStatus.Unknown, "Unknown job."));
        }

        _jobs[jobId] = AgentJobStatus.Rejected;
        return Task.FromResult(
            new AgentDecisionSessionResult(true, AgentJobStatus.Rejected, "Rejected (null session stub)."));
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
