using LightMediator;
using Microsoft.Extensions.DependencyInjection;
using SparkStudio.Application.Editor;
using SparkStudio.Application.Hierarchy;
using SparkStudio.Application.Projects;
using SparkStudio.Application.Selection;
using SparkStudio.Engine;

namespace SparkStudio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSparkStudioApplication(this IServiceCollection services)
    {
        services.AddSingleton<IEditorProjectStore, EditorProjectStore>();
        services.AddSingleton<ISelectionStore, SelectionStore>();
        services.AddSingleton<IWorkspaceStore, WorkspaceStore>();
        services.AddSingleton<HierarchyService>();

        services.AddLightMediator(registration =>
        {
            registration
                .RegisterHandlersFromAssemblies(typeof(OpenProjectHandler).Assembly)
                .Validate();
        });

        return services;
    }

    public static IServiceCollection AddSparkEngine(this IServiceCollection services, bool useNativeHost = false)
    {
        if (useNativeHost)
        {
            // NativeSparkEngineSession will be implemented when SparkStudio.NativeHost is built.
            services.AddSingleton<ISparkEngineSession, NullSparkEngineSession>();
        }
        else
        {
            services.AddSingleton<ISparkEngineSession, NullSparkEngineSession>();
        }

        return services;
    }
}
