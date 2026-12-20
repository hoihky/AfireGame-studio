using System.Runtime.InteropServices;
using System.Text;
using AfireStudio.Contracts.Agent;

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
    private const int JobIdCapacity = 128;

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

    public static bool TryAgentSubmit(IntPtr host, AgentModality modality, string prompt, out string? jobId)
    {
        jobId = null;
        var buffer = new byte[JobIdCapacity];
        var code = afirestudio_host_agent_submit(host, (int)modality, prompt, buffer, JobIdCapacity);
        if (code != 0)
        {
            return false;
        }

        var terminator = Array.IndexOf(buffer, (byte)0);
        var length = terminator < 0 ? buffer.Length : terminator;
        jobId = Encoding.UTF8.GetString(buffer, 0, length);
        return !string.IsNullOrEmpty(jobId);
    }

    public static bool TryAgentPoll(IntPtr host, string jobId, out AgentJobStatus status)
    {
        status = AgentJobStatus.Unknown;
        var code = afirestudio_host_agent_poll(host, jobId, out var nativeStatus);
        if (code != 0)
        {
            return false;
        }

        status = (AgentJobStatus)nativeStatus;
        return true;
    }

    public static bool TryAgentAccept(IntPtr host, string jobId) =>
        afirestudio_host_agent_accept(host, jobId) == 0;

    public static bool TryAgentReject(IntPtr host, string jobId) =>
        afirestudio_host_agent_reject(host, jobId) == 0;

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

    [DllImport(Lib, EntryPoint = "afirestudio_host_agent_submit")]
    private static extern int afirestudio_host_agent_submit(
        IntPtr host,
        int modality,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string prompt,
        byte[] outJobId,
        int outJobIdCapacity);

    [DllImport(Lib, EntryPoint = "afirestudio_host_agent_poll")]
    private static extern int afirestudio_host_agent_poll(
        IntPtr host,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string jobId,
        out int outStatus);

    [DllImport(Lib, EntryPoint = "afirestudio_host_agent_accept")]
    private static extern int afirestudio_host_agent_accept(
        IntPtr host,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string jobId);

    [DllImport(Lib, EntryPoint = "afirestudio_host_agent_reject")]
    private static extern int afirestudio_host_agent_reject(
        IntPtr host,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string jobId);
}
