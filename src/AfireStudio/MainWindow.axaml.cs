using Avalonia.Controls;
using Avalonia.Interactivity;
using AfireStudio.Contracts.Editor;
using AfireStudio.ViewModels;

namespace AfireStudio;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
