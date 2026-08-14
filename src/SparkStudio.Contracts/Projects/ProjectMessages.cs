using LightMediator;

namespace SparkStudio.Contracts.Projects;

public sealed record OpenProjectCommand(string ProjectPath) : IRequest<OpenProjectResult>;

public sealed record OpenProjectResult(bool Success, string Message, string? ProjectName);

public sealed record GetProjectInfoQuery : IRequest<ProjectInfoDto?>;

public sealed record ProjectInfoDto(string Name, string RootPath, bool IsDirty);
