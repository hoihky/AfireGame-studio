using LightMediator;
using SparkStudio.Contracts.Selection;

namespace SparkStudio.Application.Selection;

public interface ISelectionStore
{
    string? SelectedEntityId { get; }

    string? SelectedDisplayName { get; }

    void Set(string? entityId, string? displayName);
}

public sealed class SelectionStore : ISelectionStore
{
    public string? SelectedEntityId { get; private set; }

    public string? SelectedDisplayName { get; private set; }

    public void Set(string? entityId, string? displayName)
    {
        SelectedEntityId = entityId;
        SelectedDisplayName = displayName;
    }
}

public sealed class SelectEntityHandler(ISelectionStore selection, IMediator mediator)
    : IRequestHandler<SelectEntityCommand, Unit>
{
    public async Task<Unit> HandleAsync(SelectEntityCommand request, CancellationToken cancellationToken)
    {
        selection.Set(request.EntityId, request.EntityId);
        await mediator.PublishAsync(
            new SelectionChangedNotification(request.EntityId, request.EntityId),
            cancellationToken);
        return Unit.Value;
    }
}
