using LightMapper;

namespace SparkStudio.Core.Hierarchy;

/// <summary>Editor-side hierarchy node (mapped from engine snapshots).</summary>
[LightMap(typeof(HierarchyNodeSnapshot), Bidirectional = true)]
public sealed partial class HierarchyNodeDto
{
    public string Id { get; set; } = "";

    public string? ParentId { get; set; }

    public string Name { get; set; } = "GameObject";

    public bool IsExpanded { get; set; } = true;

    public IReadOnlyList<string> ComponentTypeNames { get; set; } = Array.Empty<string>();
}

/// <summary>Plain snapshot shape produced by the engine bridge before LightMapper conversion.</summary>
public sealed partial class HierarchyNodeSnapshot
{
    public string Id { get; set; } = "";

    public string? ParentId { get; set; }

    public string Name { get; set; } = "GameObject";

    public bool IsExpanded { get; set; } = true;

    public List<string> ComponentTypeNames { get; set; } = new();
}
