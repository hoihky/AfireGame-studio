namespace SparkStudio.Engine;

/// <summary>Public surface for locating the SparkStudio.NativeHost shared library.</summary>
public static class NativeHostLibrary
{
    public static bool IsAvailable => Native.NativeHostLocator.IsAvailable;

    public static bool TryGetPath(out string path) => Native.NativeHostLocator.TryGetLibraryPath(out path);
}
