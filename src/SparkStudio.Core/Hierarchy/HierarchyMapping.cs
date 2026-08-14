using LightMapper.Generated;
using SparkStudio.Core.Hierarchy;

namespace SparkStudio.Core.Hierarchy;

public static class HierarchyMapping
{
    public static HierarchyNodeDto ToDto(HierarchyNodeSnapshot snapshot) =>
        Maps.Map<HierarchyNodeSnapshot, HierarchyNodeDto>(snapshot);

    public static HierarchyNodeDto FromEngineNode(
        string id,
        string? parentId,
        string name,
        IReadOnlyList<string> componentTypeNames) =>
        ToDto(new HierarchyNodeSnapshot
        {
            Id = id,
            ParentId = parentId,
            Name = name,
            ComponentTypeNames = componentTypeNames.ToList(),
        });
}
