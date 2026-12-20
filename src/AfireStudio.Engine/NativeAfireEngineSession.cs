using AfireStudio.Contracts.Agent;
using AfireStudio.Contracts.Editor;
using AfireStudio.Engine.Native;

namespace AfireStudio.Engine;

/// <summary>
/// Drives <c>AfireStudio.NativeHost</c> via <c>afirestudio_host_*</c> on a background frame loop.
/// </summary>
public sealed class NativeAfireEngineSession : IAfireEngineSession
{
    private readonly Lock _sync = new();
    private IntPtr _host = IntPtr.Zero;
    private CancellationTokenSource? _frameLoopCts;
    private Task? _frameLoopTask;

    public AfireEngineConnectionState State { get; private set; } = AfireEngineConnectionState.Disconnected;

    public string StatusMessage { get; private set; } = "Native host not connected.";

    public EditorWorkspaceMode WorkspaceMode { get; private set; } = EditorWorkspaceMode.ThreeD;

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (State == AfireEngineConnectionState.Connected)
        {
            return;
        }

        State = AfireEngineConnectionState.Connecting;
        StatusMessage = "Connecting native host…";

        try
        {
            AfireStudioHostNative.EnsureLoaded();
            var host = AfireStudioHostNative.Create("Afire Studio");
            if (host == IntPtr.Zero)
            {
                State = AfireEngineConnectionState.Failed;
                StatusMessage = "afirestudio_host_create returned null.";
                return;
            }

            lock (_sync)
            {
                _host = host;
            }

            AfireStudioHostNative.SetWorkspaceMode(host, ToNativeMode(WorkspaceMode));
            StartFrameLoop();

            var hostNote = AfireStudioHostNative.GetLastError(host);
            State = AfireEngineConnectionState.Connected;
            StatusMessage = string.IsNullOrWhiteSpace(hostNote)
                ? "Native host connected."
                : $"Native host connected — {hostNote}";
        }
        catch (Exception ex)
        {
            State = AfireEngineConnectionState.Failed;
            StatusMessage = $"Native host failed: {ex.Message}";
        }

        await Task.CompletedTask;
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        await StopFrameLoopAsync();

        lock (_sync)
        {
            if (_host != IntPtr.Zero)
            {
                AfireStudioHostNative.Destroy(_host);
                _host = IntPtr.Zero;
            }
        }

        State = AfireEngineConnectionState.Disconnected;
        StatusMessage = "Native host disconnected.";
    }

    public async Task SetViewportRectAsync(AfireViewportRect rect, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        lock (_sync)
        {
            if (_host == IntPtr.Zero)
            {
                return;
            }

            AfireStudioHostNative.SetViewportScissor(
                _host,
                new NativeViewportRect
                {
                    X = rect.X,
                    Y = rect.Y,
                    Width = rect.Width,
                    Height = rect.Height,
                });
        }
    }

    public async Task SetWorkspaceModeAsync(EditorWorkspaceMode mode, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        WorkspaceMode = mode;

        lock (_sync)
        {
            if (_host != IntPtr.Zero)
            {
                AfireStudioHostNative.SetWorkspaceMode(_host, ToNativeMode(mode));
            }
        }
    }

    public async Task<AgentSubmitResult> SubmitAgentJobAsync(
        AgentModality modality,
        string prompt,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        lock (_sync)
        {
            if (_host == IntPtr.Zero)
            {
                return new AgentSubmitResult(false, null, "Native host is not connected.");
            }

            if (!AfireStudioHostNative.TryAgentSubmit(_host, modality, prompt, out var jobId))
            {
                var error = AfireStudioHostNative.GetLastError(_host) ?? "agent_submit failed.";
                return new AgentSubmitResult(false, null, error);
            }

            return new AgentSubmitResult(true, jobId, $"Submitted {modality} job {jobId}.");
        }
    }

    public async Task<AgentPollResult> PollAgentJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        lock (_sync)
        {
            if (_host == IntPtr.Zero)
            {
                return new AgentPollResult(false, AgentJobStatus.Unknown, "Native host is not connected.");
            }

            if (!AfireStudioHostNative.TryAgentPoll(_host, jobId, out var status))
            {
                var error = AfireStudioHostNative.GetLastError(_host) ?? "agent_poll failed.";
                return new AgentPollResult(false, AgentJobStatus.Unknown, error);
            }

            return new AgentPollResult(true, status, $"Status: {status}");
        }
    }

    public async Task<AgentDecisionSessionResult> AcceptAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        lock (_sync)
        {
            if (_host == IntPtr.Zero)
            {
                return new AgentDecisionSessionResult(false, AgentJobStatus.Unknown, "Native host is not connected.");
            }

            if (!AfireStudioHostNative.TryAgentAccept(_host, jobId))
            {
                var error = AfireStudioHostNative.GetLastError(_host) ?? "agent_accept failed.";
                return new AgentDecisionSessionResult(false, AgentJobStatus.Unknown, error);
            }

            return new AgentDecisionSessionResult(true, AgentJobStatus.Accepted, $"Accepted {jobId}.");
        }
    }

    public async Task<AgentDecisionSessionResult> RejectAgentJobAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        lock (_sync)
        {
            if (_host == IntPtr.Zero)
            {
                return new AgentDecisionSessionResult(false, AgentJobStatus.Unknown, "Native host is not connected.");
            }

            if (!AfireStudioHostNative.TryAgentReject(_host, jobId))
            {
                var error = AfireStudioHostNative.GetLastError(_host) ?? "agent_reject failed.";
                return new AgentDecisionSessionResult(false, AgentJobStatus.Unknown, error);
            }

            return new AgentDecisionSessionResult(true, AgentJobStatus.Rejected, $"Rejected {jobId}.");
        }
    }

    public IReadOnlyList<EngineHierarchyNode> GetHierarchySnapshot()
    {
        // Hierarchy JSON API is Phase A1 — mirror demo data until afirestudio_host_get_hierarchy_json exists.
        return WorkspaceMode == EditorWorkspaceMode.TwoD
            ?
            [
                new EngineHierarchyNode("native-root", null, "Main", ["Transform", "Camera2D"]),
                new EngineHierarchyNode("native-sprite", "native-root", "Player", ["Transform", "Sprite", "Rigidbody2D"]),
            ]
            :
            [
                new EngineHierarchyNode("native-root", null, "Scene", ["Transform"]),
                new EngineHierarchyNode("native-sun", "native-root", "Sun", ["Transform", "DirectionalLight"]),
                new EngineHierarchyNode("native-cube", "native-root", "Cube", ["Transform", "Mesh", "Material"]),
            ];
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync();
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (State != AfireEngineConnectionState.Connected)
        {
            await ConnectAsync(cancellationToken);
        }
    }

    private void StartFrameLoop()
    {
        _frameLoopCts = new CancellationTokenSource();
        var token = _frameLoopCts.Token;

        _frameLoopTask = Task.Run(
            () =>
            {
                while (!token.IsCancellationRequested)
                {
                    lock (_sync)
                    {
                        if (_host != IntPtr.Zero)
                        {
                            AfireStudioHostNative.RunFrame(_host);
                        }
                    }

                    Thread.Sleep(16);
                }
            },
            token);
    }

    private async Task StopFrameLoopAsync()
    {
        if (_frameLoopCts is null)
        {
            return;
        }

        await _frameLoopCts.CancelAsync();
        if (_frameLoopTask is not null)
        {
            try
            {
                await _frameLoopTask;
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping the frame loop.
            }
        }

        _frameLoopCts.Dispose();
        _frameLoopCts = null;
        _frameLoopTask = null;
    }

    private static NativeWorkspaceMode ToNativeMode(EditorWorkspaceMode mode) =>
        mode == EditorWorkspaceMode.TwoD ? NativeWorkspaceMode.TwoD : NativeWorkspaceMode.ThreeD;
}
