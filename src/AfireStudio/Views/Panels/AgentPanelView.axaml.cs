using Avalonia.Controls;
using Avalonia.Interactivity;
using AfireStudio.ViewModels;

namespace AfireStudio.Views.Panels;

public partial class AgentPanelView : UserControl
{
    public AgentPanelView()
    {
        InitializeComponent();
    }

    private async void OnSubmitClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel agent)
        {
            await agent.SubmitAsync();
        }
    }

    private async void OnAcceptClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel agent)
        {
            await agent.AcceptAsync();
        }
    }

    private async void OnRejectClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is AgentViewModel agent)
        {
            await agent.RejectAsync();
        }
    }
}
