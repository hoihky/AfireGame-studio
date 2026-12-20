using LightMediator;

namespace AfireStudio.Contracts.Editor;

public sealed record SetWorkspaceModeCommand(EditorWorkspaceMode Mode) : IRequest;

public sealed record WorkspaceModeChangedNotification(EditorWorkspaceMode Mode) : INotification;

public sealed record GetWorkspaceModeQuery : IRequest<EditorWorkspaceMode>;
