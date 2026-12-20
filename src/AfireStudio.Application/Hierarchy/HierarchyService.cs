using AfireStudio.Core.Hierarchy;
using AfireStudio.Engine;

namespace AfireStudio.Application.Hierarchy;

public sealed class HierarchyService(IAfireEngineSession engineSession)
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
