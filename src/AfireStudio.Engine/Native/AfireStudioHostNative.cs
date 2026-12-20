using System.Runtime.InteropServices;

namespace AfireStudio.Engine.Native;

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

internal static class AfireStudioHostNative
{
    private const string Lib = NativeHostLocator.LibraryName;

    public static void EnsureLoaded()
    {
        NativeHostLocator.EnsureResolverRegistered();
        if (!NativeHostLocator.IsAvailable)
        {
            throw new InvalidOperationException(
                "AfireStudio.NativeHost not found. Build native/ with cmake or set AFIRESTUDIO_NATIVE_HOST.");
        }
    }

    public static IntPtr Create(string windowTitle) => afirestudio_host_create(windowTitle);

    public static void Destroy(IntPtr host) => afirestudio_host_destroy(host);

    public static int RunFrame(IntPtr host) => afirestudio_host_run_frame(host);

    public static void SetViewportScissor(IntPtr host, NativeViewportRect rect) =>
        afirestudio_host_set_viewport_scissor(host, rect);

    public static void SetWorkspaceMode(IntPtr host, NativeWorkspaceMode mode) =>
        afirestudio_host_set_workspace_mode(host, mode);

    public static string? GetLastError(IntPtr host)
    {
        var ptr = afirestudio_host_last_error(host);
        return ptr == IntPtr.Zero ? null : Marshal.PtrToStringUTF8(ptr);
    }

    [DllImport(Lib, EntryPoint = "afirestudio_host_create")]
    private static extern IntPtr afirestudio_host_create(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string windowTitle);

    [DllImport(Lib, EntryPoint = "afirestudio_host_destroy")]
    private static extern void afirestudio_host_destroy(IntPtr host);

    [DllImport(Lib, EntryPoint = "afirestudio_host_run_frame")]
    private static extern int afirestudio_host_run_frame(IntPtr host);

    [DllImport(Lib, EntryPoint = "afirestudio_host_set_viewport_scissor")]
    private static extern void afirestudio_host_set_viewport_scissor(IntPtr host, NativeViewportRect rect);

    [DllImport(Lib, EntryPoint = "afirestudio_host_set_workspace_mode")]
    private static extern void afirestudio_host_set_workspace_mode(IntPtr host, NativeWorkspaceMode mode);

    [DllImport(Lib, EntryPoint = "afirestudio_host_last_error")]
    private static extern IntPtr afirestudio_host_last_error(IntPtr host);
}
