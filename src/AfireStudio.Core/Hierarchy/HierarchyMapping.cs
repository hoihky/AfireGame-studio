using LightMapper.Generated;
using AfireStudio.Core.Hierarchy;

namespace AfireStudio.Core.Hierarchy;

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
