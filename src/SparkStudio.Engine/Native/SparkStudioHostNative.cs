using System.Runtime.InteropServices;

namespace SparkStudio.Engine.Native;

internal enum NativeWorkspaceMode
{
    TwoD = 0,
    ThreeD = 1,
}

[StructLayout(LayoutKind.Sequential)]
internal struct NativeViewportRect
{
    public int X;
    public int Y;
    public int Width;
    public int Height;
}

internal static class SparkStudioHostNative
{
    private const string Lib = NativeHostLocator.LibraryName;

    public static void EnsureLoaded()
    {
        NativeHostLocator.EnsureResolverRegistered();
        if (!NativeHostLocator.IsAvailable)
        {
            throw new InvalidOperationException(
                "SparkStudio.NativeHost not found. Build native/ with cmake or set SPARKSTUDIO_NATIVE_HOST.");
        }
    }

    public static IntPtr Create(string windowTitle) => sparkstudio_host_create(windowTitle);

    public static void Destroy(IntPtr host) => sparkstudio_host_destroy(host);

    public static int RunFrame(IntPtr host) => sparkstudio_host_run_frame(host);

    public static void SetViewportScissor(IntPtr host, NativeViewportRect rect) =>
        sparkstudio_host_set_viewport_scissor(host, rect);

    public static void SetWorkspaceMode(IntPtr host, NativeWorkspaceMode mode) =>
        sparkstudio_host_set_workspace_mode(host, mode);

    public static string? GetLastError(IntPtr host)
    {
        var ptr = sparkstudio_host_last_error(host);
        return ptr == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(ptr);
    }

    [DllImport(Lib, EntryPoint = "sparkstudio_host_create")]
    private static extern IntPtr sparkstudio_host_create(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string windowTitle);

    [DllImport(Lib, EntryPoint = "sparkstudio_host_destroy")]
    private static extern void sparkstudio_host_destroy(IntPtr host);

    [DllImport(Lib, EntryPoint = "sparkstudio_host_run_frame")]
    private static extern int sparkstudio_host_run_frame(IntPtr host);

    [DllImport(Lib, EntryPoint = "sparkstudio_host_set_viewport_scissor")]
    private static extern void sparkstudio_host_set_viewport_scissor(IntPtr host, NativeViewportRect rect);

    [DllImport(Lib, EntryPoint = "sparkstudio_host_set_workspace_mode")]
    private static extern void sparkstudio_host_set_workspace_mode(IntPtr host, NativeWorkspaceMode mode);

    [DllImport(Lib, EntryPoint = "sparkstudio_host_last_error")]
    private static extern IntPtr sparkstudio_host_last_error(IntPtr host);
}
