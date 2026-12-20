using LightMediator;
using AfireStudio.Contracts.Editor;
using AfireStudio.Engine;

namespace AfireStudio.Application.Editor;

public interface IWorkspaceStore
{
    EditorWorkspaceMode Mode { get; }

    void Set(EditorWorkspaceMode mode);
}

public sealed class WorkspaceStore : IWorkspaceStore
{
    public EditorWorkspaceMode Mode { get; private set; } = EditorWorkspaceMode.ThreeD;

    public void Set(EditorWorkspaceMode mode) => Mode = mode;
}

public sealed class SetWorkspaceModeHandler(
    IWorkspaceStore workspace,
    IAfireEngineSession engine,
    IMediator mediator)
    : IRequestHandler<SetWorkspaceModeCommand, Unit>
{
    public async Task<Unit> HandleAsync(SetWorkspaceModeCommand request, CancellationToken cancellationToken)
    {
        workspace.Set(request.Mode);
        await engine.SetWorkspaceModeAsync(request.Mode, cancellationToken);
        await mediator.PublishAsync(new WorkspaceModeChangedNotification(request.Mode), cancellationToken);
        return Unit.Value;
    }
}

public sealed class GetWorkspaceModeHandler(IWorkspaceStore workspace)
    : IRequestHandler<GetWorkspaceModeQuery, EditorWorkspaceMode>
{
    public Task<EditorWorkspaceMode> HandleAsync(GetWorkspaceModeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(workspace.Mode);
}
