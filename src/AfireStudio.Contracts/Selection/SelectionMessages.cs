using LightMediator;

namespace AfireStudio.Contracts.Selection;

public sealed record SelectEntityCommand(string? EntityId) : IRequest;

public sealed record SelectionChangedNotification(string? EntityId, string? DisplayName) : INotification;
