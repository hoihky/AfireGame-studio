using LightMediator;
using SparkStudio.Contracts.Projects;
using SparkStudio.Core.Projects;

namespace SparkStudio.Application.Projects;

public interface IEditorProjectStore
{
    EditorProject? Current { get; }

    void Set(EditorProject project);
}

public sealed class EditorProjectStore : IEditorProjectStore
{
    public EditorProject? Current { get; private set; }

    public void Set(EditorProject project) => Current = project;
}

public sealed class OpenProjectHandler(IEditorProjectStore store) : IRequestHandler<OpenProjectCommand, OpenProjectResult>
{
    public Task<OpenProjectResult> HandleAsync(OpenProjectCommand request, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(request.ProjectPath))
        {
            return Task.FromResult(new OpenProjectResult(false, "Folder does not exist.", null));
        }

        var manifestPath = Path.Combine(request.ProjectPath, "project.spark");
        if (!File.Exists(manifestPath))
        {
            return Task.FromResult(new OpenProjectResult(
                false,
                "Not a Spark Studio project (missing project.spark).",
                null));
        }

        var name = Path.GetFileName(request.ProjectPath.TrimEnd(Path.DirectorySeparatorChar));
        store.Set(new EditorProject
        {
            Name = name,
            RootPath = request.ProjectPath,
            IsDirty = false,
        });

        return Task.FromResult(new OpenProjectResult(true, "Project opened.", name));
    }
}

public sealed class GetProjectInfoHandler(IEditorProjectStore store)
    : IRequestHandler<GetProjectInfoQuery, ProjectInfoDto?>
{
    public Task<ProjectInfoDto?> HandleAsync(GetProjectInfoQuery request, CancellationToken cancellationToken)
    {
        if (store.Current is null)
        {
            return Task.FromResult<ProjectInfoDto?>(null);
        }

        return Task.FromResult<ProjectInfoDto?>(new ProjectInfoDto(
            store.Current.Name,
            store.Current.RootPath,
            store.Current.IsDirty));
    }
}
