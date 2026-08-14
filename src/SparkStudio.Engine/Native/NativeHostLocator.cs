using System.Runtime.InteropServices;

namespace SparkStudio.Engine.Native;

internal static class NativeHostLocator
{
    public const string LibraryName = "SparkStudio.NativeHost";

    private static bool _resolverRegistered;
    private static string? _resolvedPath;

    public static bool IsAvailable => TryGetLibraryPath(out _);

    public static bool TryGetLibraryPath(out string path)
    {
        if (_resolvedPath is not null)
        {
            path = _resolvedPath;
            return true;
        }

        foreach (var candidate in GetCandidatePaths())
        {
            if (File.Exists(candidate))
            {
                _resolvedPath = candidate;
                path = candidate;
                return true;
            }
        }

        path = string.Empty;
        return false;
    }

    public static void EnsureResolverRegistered()
    {
        if (_resolverRegistered)
        {
            return;
        }

        NativeLibrary.SetDllImportResolver(
            typeof(NativeHostLocator).Assembly,
            (libraryName, _, _) =>
            {
                if (libraryName != LibraryName)
                {
                    return IntPtr.Zero;
                }

                return TryGetLibraryPath(out var path)
                    ? NativeLibrary.Load(path)
                    : IntPtr.Zero;
            });

        _resolverRegistered = true;
    }

    private static IEnumerable<string> GetCandidatePaths()
    {
        var envPath = Environment.GetEnvironmentVariable("SPARKSTUDIO_NATIVE_HOST");
        if (!string.IsNullOrWhiteSpace(envPath))
        {
            yield return envPath;
        }

        foreach (var fileName in GetPlatformLibraryFileNames())
        {
            yield return Path.Combine(AppContext.BaseDirectory, fileName);
        }

        var repoRoot = FindRepoRoot();
        if (repoRoot is not null)
        {
            foreach (var fileName in GetPlatformLibraryFileNames())
            {
                yield return Path.Combine(repoRoot, "native", "build", fileName);
            }
        }
    }

    private static string? FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "SparkStudio.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static IEnumerable<string> GetPlatformLibraryFileNames()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            yield return "SparkStudio.NativeHost.dylib";
            yield return "libSparkStudio.NativeHost.dylib";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            yield return "SparkStudio.NativeHost.dll";
        }
        else
        {
            yield return "SparkStudio.NativeHost.so";
            yield return "libSparkStudio.NativeHost.so";
        }
    }
}
