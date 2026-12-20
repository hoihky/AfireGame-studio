using LightMediator;
using Microsoft.Extensions.DependencyInjection;
using AfireStudio.Application.Editor;
using AfireStudio.Application.Hierarchy;
using AfireStudio.Application.Projects;
using AfireStudio.Application.Selection;
using AfireStudio.Engine;

namespace AfireStudio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAfireStudioApplication(this IServiceCollection services)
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

    public static IServiceCollection AddAfireEngine(this IServiceCollection services, bool useNativeHost = true)
    {
        if (useNativeHost && NativeHostLibrary.IsAvailable)
        {
            services.AddSingleton<IAfireEngineSession, NativeAfireEngineSession>();
        }
        else
        {
            services.AddSingleton<IAfireEngineSession, NullAfireEngineSession>();
        }

        return services;
    }
}
