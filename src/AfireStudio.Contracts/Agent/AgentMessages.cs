using LightMediator;

namespace AfireStudio.Contracts.Agent;

public sealed record StartGenerateCommand(AgentModality Modality, string Prompt)
    : IRequest<StartGenerateResult>;

public sealed record StartGenerateResult(bool Success, string? JobId, string Message);

public sealed record PollAgentJobQuery(string JobId) : IRequest<PollAgentJobResult>;

public sealed record PollAgentJobResult(bool Success, AgentJobStatus Status, string Message);

public sealed record AcceptAgentJobCommand(string JobId) : IRequest<AgentDecisionResult>;

public sealed record RejectAgentJobCommand(string JobId) : IRequest<AgentDecisionResult>;

public sealed record AgentDecisionResult(bool Success, AgentJobStatus Status, string Message);

public sealed record AgentJobStatusChangedNotification(string JobId, AgentJobStatus Status) : INotification;
