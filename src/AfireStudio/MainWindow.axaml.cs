using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SastrugiUI.Controls.Professional;
using AfireStudio.Contracts.Editor;
using AfireStudio.ViewModels;
using AfireStudio.Views.Panels;

namespace AfireStudio;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<SastrugiDockPane> _toolPanes = new();
    private readonly ObservableCollection<ISastrugiDocument> _documents = new();
    private bool _shellInitialized;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (_shellInitialized || DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        InitializeDockShell(viewModel);
        _shellInitialized = true;
    }

    private void InitializeDockShell(MainWindowViewModel viewModel)
    {
        var hierarchy = new HierarchyPanelView { DataContext = viewModel };
        var inspector = new InspectorPanelView { DataContext = viewModel };
        var agent = new AgentPanelView { DataContext = viewModel.Agent };
        var viewport = new ViewportPanelView { DataContext = viewModel };

        _toolPanes.Add(new SastrugiDockPane("Hierarchy", hierarchy, SastrugiDockZone.Left)
        {
            Order = 0,
            PreferredLength = 260,
            IsSelected = true,
        });
        _toolPanes.Add(new SastrugiDockPane("Inspector", inspector, SastrugiDockZone.Right)
        {
            Order = 0,
            PreferredLength = 300,
            IsSelected = true,
        });
        _toolPanes.Add(new SastrugiDockPane("Agent", agent, SastrugiDockZone.Right)
        {
            Order = 1,
            PreferredLength = 320,
        });

        var viewportDocument = new SastrugiDocument("Viewport", viewport);
        _documents.Add(viewportDocument);

        DockHost.ToolPanes = _toolPanes;
        DockHost.Documents = _documents;
        DockHost.SelectedDocument = viewportDocument;
    }

    private async void OnOpenSampleProjectClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            await viewModel.OpenSampleProjectAsync();
        }
    }

    private async void OnWorkspace2DClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            await viewModel.SetWorkspaceModeAsync(EditorWorkspaceMode.TwoD);
        }
    }

    private async void OnWorkspace3DClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            await viewModel.SetWorkspaceModeAsync(EditorWorkspaceMode.ThreeD);
        }
    }
}
