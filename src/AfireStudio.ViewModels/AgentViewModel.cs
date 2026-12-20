using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using LightMediator;
using AfireStudio.Contracts.Agent;

namespace AfireStudio.ViewModels;

/// <summary>Agent pane state: prompt → submit → poll → accept/reject via LightMediator.</summary>
public sealed class AgentViewModel : INotifyPropertyChanged
{
    private readonly IMediator _mediator;
    private string _prompt = "";
    private AgentModality _selectedModality = AgentModality.Mesh;
    private string? _activeJobId;
    private AgentJobStatus _jobStatus = AgentJobStatus.Unknown;
    private string _jobStatusText = "Idle";
    private bool _isBusy;
    private bool _canAcceptReject;

    public AgentViewModel(IMediator mediator)
    {
        _mediator = mediator;
        AvailableModalities = new ObservableCollection<AgentModality>(
            Enum.GetValues<AgentModality>());
    }

    public ObservableCollection<AgentModality> AvailableModalities { get; }

    public string Prompt
    {
        get => _prompt;
        set => SetField(ref _prompt, value);
    }

    public AgentModality SelectedModality
    {
        get => _selectedModality;
        set => SetField(ref _selectedModality, value);
    }

    public string? ActiveJobId
    {
        get => _activeJobId;
        private set => SetField(ref _activeJobId, value);
    }

    public AgentJobStatus JobStatus
    {
        get => _jobStatus;
        private set
        {
            if (!SetField(ref _jobStatus, value))
            {
                return;
            }

            JobStatusText = value == AgentJobStatus.Unknown ? "Idle" : value.ToString();
            CanAcceptReject = value == AgentJobStatus.PreviewReady;
        }
    }

    public string JobStatusText
    {
        get => _jobStatusText;
        private set => SetField(ref _jobStatusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set => SetField(ref _isBusy, value);
    }

    public bool CanAcceptReject
    {
        get => _canAcceptReject;
        private set => SetField(ref _canAcceptReject, value);
    }

    public async Task SubmitAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(Prompt))
        {
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _mediator.SendAsync(new StartGenerateCommand(SelectedModality, Prompt.Trim()));
            if (!result.Success || result.JobId is null)
            {
                JobStatus = AgentJobStatus.Failed;
                JobStatusText = result.Message;
                ActiveJobId = null;
                return;
            }

            ActiveJobId = result.JobId;
            JobStatus = AgentJobStatus.Queued;
            JobStatusText = result.Message;
            await PollUntilTerminalAsync(result.JobId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task AcceptAsync()
    {
        if (ActiveJobId is null || !CanAcceptReject)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _mediator.SendAsync(new AcceptAgentJobCommand(ActiveJobId));
            JobStatus = result.Status;
            JobStatusText = result.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task RejectAsync()
    {
        if (ActiveJobId is null)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _mediator.SendAsync(new RejectAgentJobCommand(ActiveJobId));
            JobStatus = result.Status;
            JobStatusText = result.Message;
            CanAcceptReject = false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task PollUntilTerminalAsync(string jobId)
    {
        for (var attempt = 0; attempt < 8; attempt++)
        {
            var poll = await _mediator.SendAsync(new PollAgentJobQuery(jobId));
            if (!poll.Success)
            {
                JobStatus = AgentJobStatus.Failed;
                JobStatusText = poll.Message;
                return;
            }

            JobStatus = poll.Status;
            JobStatusText = poll.Message;

            if (poll.Status is AgentJobStatus.PreviewReady
                or AgentJobStatus.Accepted
                or AgentJobStatus.Rejected
                or AgentJobStatus.Failed)
            {
                return;
            }

            await Task.Delay(50);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
