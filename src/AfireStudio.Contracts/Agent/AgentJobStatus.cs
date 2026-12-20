namespace AfireStudio.Contracts.Agent;

/// <summary>Job lifecycle status (matches native <c>AfireStudioAgentJobStatus</c>).</summary>
public enum AgentJobStatus
{
    Unknown = 0,
    Queued = 1,
    Running = 2,
    PreviewReady = 3,
    Accepted = 4,
    Rejected = 5,
    Failed = 6,
}
