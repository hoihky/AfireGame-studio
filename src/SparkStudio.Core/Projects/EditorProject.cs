namespace SparkStudio.Core.Projects;

public sealed class EditorProject
{
    public string Name { get; set; } = "Untitled";

    public string RootPath { get; set; } = "";

    public string ScenesPath => Path.Combine(RootPath, "scenes");

    public string AssetsPath => Path.Combine(RootPath, "assets");

    public string MainSceneFile => Path.Combine(ScenesPath, "main.sparkscene");

    public bool IsDirty { get; set; }

    public static EditorProject CreateNew(string rootPath, string name)
    {
        Directory.CreateDirectory(rootPath);
        Directory.CreateDirectory(Path.Combine(rootPath, "assets"));
        Directory.CreateDirectory(Path.Combine(rootPath, "assets", "sprites"));
        Directory.CreateDirectory(Path.Combine(rootPath, "assets", "tilesets"));
        Directory.CreateDirectory(Path.Combine(rootPath, "assets", "models"));
        Directory.CreateDirectory(Path.Combine(rootPath, "assets", "materials"));
        Directory.CreateDirectory(Path.Combine(rootPath, "assets", "audio"));
        Directory.CreateDirectory(Path.Combine(rootPath, "scenes"));
        Directory.CreateDirectory(Path.Combine(rootPath, "scripts"));

        var project = new EditorProject
        {
            Name = name,
            RootPath = rootPath,
            IsDirty = true,
        };

        File.WriteAllText(
            Path.Combine(rootPath, "project.spark"),
            $$"""
            {
              "format": "spark_project_v1",
              "name": "{{name}}",
              "mainScene": "scenes/main.sparkscene",
              "assetsRoot": "assets"
            }
            """);

        return project;
    }
}
