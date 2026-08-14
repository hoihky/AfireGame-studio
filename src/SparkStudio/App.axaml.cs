using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SkyUI.Core;
using SkyUI.Core.Theming;
using SkyUI.Themes.Sky;
using SparkStudio.Application;
using SparkStudio.Engine;
using SparkStudio.ViewModels;

namespace SparkStudio;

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
        services.AddSparkStudioApplication();
        services.AddSparkEngine(useNativeHost: true);
        services.AddSingleton<MainWindowViewModel>();
        Services = services.BuildServiceProvider();

        _ = Services.GetRequiredService<ISparkEngineSession>().ConnectAsync();

        SkyTheme.Apply(this, new SkyThemeOptions
        {
            AccentColor = SkyThemeProperties.GetAccentOverride(this),
            Density = SkyThemeProperties.GetDensity(this),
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
