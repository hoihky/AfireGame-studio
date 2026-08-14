using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using LightMediator;
using SparkStudio.Application.Hierarchy;
using SparkStudio.Application.Projects;
using SparkStudio.Application.Selection;
using SparkStudio.Contracts.Editor;
using SparkStudio.Contracts.Projects;
using SparkStudio.Contracts.Selection;
using SparkStudio.Core.Hierarchy;
using SparkStudio.Core.Projects;
using SparkStudio.Engine;

namespace SparkStudio.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly IMediator _mediator;
    private readonly HierarchyService _hierarchy;
    private readonly ISparkEngineSession _engineSession;

    private string _statusText = "Ready";
    private string _projectTitle = "No project";
    private string? _selectedEntityId;
    private EditorWorkspaceMode _workspaceMode = EditorWorkspaceMode.ThreeD;

    public MainWindowViewModel(IMediator mediator, HierarchyService hierarchy, ISparkEngineSession engineSession)
    {
        _mediator = mediator;
        _hierarchy = hierarchy;
        _engineSession = engineSession;
        HierarchyNodes = new ObservableCollection<HierarchyNodeDto>();
        StatusText = _engineSession.StatusMessage;
        RefreshHierarchy();
    }

    public ObservableCollection<HierarchyNodeDto> HierarchyNodes { get; }

    public EditorWorkspaceMode WorkspaceMode
    {
        get => _workspaceMode;
        set
        {
            if (!SetField(ref _workspaceMode, value))
            {
                return;
            }

            _ = SetWorkspaceModeAsync(value);
        }
    }

    public string WorkspaceModeLabel => WorkspaceMode == EditorWorkspaceMode.TwoD ? "2D" : "3D";

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public string ProjectTitle
    {
        get => _projectTitle;
        private set => SetField(ref _projectTitle, value);
    }

    public string? SelectedEntityId
    {
        get => _selectedEntityId;
        set
        {
            if (!SetField(ref _selectedEntityId, value))
            {
                return;
            }

            _ = SelectEntityAsync(value);
        }
    }

    public async Task OpenSampleProjectAsync()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "SparkStudio", "SampleProject");
        if (!Directory.Exists(tempRoot))
        {
            EditorProject.CreateNew(tempRoot, "SampleProject");
        }

        var result = await _mediator.SendAsync(new OpenProjectCommand(tempRoot));
        StatusText = result.Message;
        if (result.Success)
        {
            ProjectTitle = result.ProjectName ?? "Project";
            RefreshHierarchy();
        }
    }

    public async Task SetWorkspaceModeAsync(EditorWorkspaceMode mode)
    {
        await _mediator.SendAsync(new SetWorkspaceModeCommand(mode));
        OnPropertyChanged(nameof(WorkspaceModeLabel));
        RefreshHierarchy();
        StatusText = $"Workspace: {WorkspaceModeLabel}";
    }

    private async Task SelectEntityAsync(string? entityId)
    {
        await _mediator.SendAsync(new SelectEntityCommand(entityId));
        StatusText = entityId is null ? "Selection cleared" : $"Selected {entityId}";
    }

    public void RefreshHierarchy()
    {
        HierarchyNodes.Clear();
        foreach (var node in _hierarchy.GetNodes())
        {
            HierarchyNodes.Add(node);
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
