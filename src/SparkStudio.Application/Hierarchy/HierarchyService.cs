using SparkStudio.Core.Hierarchy;
using SparkStudio.Engine;

namespace SparkStudio.Application.Hierarchy;

public sealed class HierarchyService(ISparkEngineSession engineSession)
{
    public IReadOnlyList<HierarchyNodeDto> GetNodes() =>
        engineSession
            .GetHierarchySnapshot()
            .Select(node => HierarchyMapping.FromEngineNode(
                node.Id,
                node.ParentId,
                node.Name,
                node.ComponentTypeNames))
            .ToList();
}
