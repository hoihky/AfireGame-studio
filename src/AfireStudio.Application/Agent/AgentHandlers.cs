using LightMediator;
using AfireStudio.Contracts.Agent;
using AfireStudio.Engine;

namespace AfireStudio.Application.Agent;

public sealed class StartGenerateHandler(IAfireEngineSession engine, IMediator mediator)
    : IRequestHandler<StartGenerateCommand, StartGenerateResult>
{
    public async Task<StartGenerateResult> HandleAsync(
        StartGenerateCommand request,
        CancellationToken cancellationToken)
    {
        var result = await engine.SubmitAgentJobAsync(request.Modality, request.Prompt, cancellationToken);
        if (result.Success && result.JobId is not null)
        {
            await mediator.PublishAsync(
                new AgentJobStatusChangedNotification(result.JobId, AgentJobStatus.Queued),
                cancellationToken);
        }

        return new StartGenerateResult(result.Success, result.JobId, result.Message);
    }
}

public sealed class PollAgentJobHandler(IAfireEngineSession engine, IMediator mediator)
    : IRequestHandler<PollAgentJobQuery, PollAgentJobResult>
{
    public async Task<PollAgentJobResult> HandleAsync(
        PollAgentJobQuery request,
        CancellationToken cancellationToken)
    {
        var result = await engine.PollAgentJobAsync(request.JobId, cancellationToken);
        if (result.Success)
        {
            await mediator.PublishAsync(
                new AgentJobStatusChangedNotification(request.JobId, result.Status),
                cancellationToken);
        }

        return new PollAgentJobResult(result.Success, result.Status, result.Message);
    }
}

public sealed class AcceptAgentJobHandler(IAfireEngineSession engine, IMediator mediator)
    : IRequestHandler<AcceptAgentJobCommand, AgentDecisionResult>
{
    public async Task<AgentDecisionResult> HandleAsync(
        AcceptAgentJobCommand request,
        CancellationToken cancellationToken)
    {
        var result = await engine.AcceptAgentJobAsync(request.JobId, cancellationToken);
        if (result.Success)
        {
            await mediator.PublishAsync(
                new AgentJobStatusChangedNotification(request.JobId, result.Status),
                cancellationToken);
        }

        return new AgentDecisionResult(result.Success, result.Status, result.Message);
    }
}

public sealed class RejectAgentJobHandler(IAfireEngineSession engine, IMediator mediator)
    : IRequestHandler<RejectAgentJobCommand, AgentDecisionResult>
{
    public async Task<AgentDecisionResult> HandleAsync(
        RejectAgentJobCommand request,
        CancellationToken cancellationToken)
    {
        var result = await engine.RejectAgentJobAsync(request.JobId, cancellationToken);
        if (result.Success)
        {
            await mediator.PublishAsync(
                new AgentJobStatusChangedNotification(request.JobId, result.Status),
                cancellationToken);
        }

        return new AgentDecisionResult(result.Success, result.Status, result.Message);
    }
}
