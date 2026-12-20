using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SastrugiUI.Core;
using SastrugiUI.Core.Theming;
using SastrugiUI.Themes.Sastrugi;
using AfireStudio.Application;
using AfireStudio.Engine;
using AfireStudio.ViewModels;

namespace AfireStudio;

public partial class App : Avalonia.Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        services.AddAfireStudioApplication();
        services.AddAfireEngine(useNativeHost: true);
        services.AddSingleton<AgentViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        Services = services.BuildServiceProvider();

        _ = Services.GetRequiredService<IAfireEngineSession>().ConnectAsync();

        SastrugiTheme.Apply(this, new SastrugiThemeOptions
        {
            AccentColor = SastrugiThemeProperties.GetAccentOverride(this),
            Density = SastrugiThemeProperties.GetDensity(this),
        });

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainWindowViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
