namespace Loupedeck.CoFrancePlugin;

using System.Diagnostics;
using System.Runtime.InteropServices;

/// <summary>
/// Which program answers on the port of CoFrance. With several EuroScope open, only the first
/// one gets the port: the actions always go there.
/// </summary>
public static class ApiOwner
{
    public const Int32 Port = 8080;

    private const UInt32 Owner = 4;
    private const Int32 ExtendedStyle = -20;
    private const Int32 TopMost = 8;

    /// <param name="processes">Identifiers of the EuroScope, the one in use first.</param>
    public static ApiState Judge(Int32? owner, IReadOnlyList<Int32> processes) =>
        owner is null ? processes.Count == 0 ? ApiState.NoEuroScope : ApiState.NoApi
        : !processes.Contains(owner.Value) ? ApiState.OtherProgram
        : owner != processes[0] ? ApiState.OtherWindow
        : ApiState.Ready;

    public static ApiState Find()
    {
        var processes = new HashSet<Int32>();

        foreach (var process in Process.GetProcessesByName("EuroScope"))
        {
            using (process)
            {
                processes.Add(process.Id);
            }
        }

        // From front to back, without the lists that always stay on top.
        var order = new List<Int32>();
        GetWindowThreadProcessId(GetForegroundWindow(), out var foreground);

        if (processes.Contains(foreground))
        {
            order.Add(foreground);
        }

        if (processes.Count > 0)
        {
            EnumWindows(
                (window, _) =>
                {
                    GetWindowThreadProcessId(window, out var id);

                    if (processes.Contains(id) && IsWindowVisible(window) && GetWindow(window, Owner) == IntPtr.Zero && (GetWindowLong(window, ExtendedStyle) & TopMost) == 0)
                    {
                        order.Add(id);
                    }

                    return true;
                },
                IntPtr.Zero);
        }

        return Judge(Listener(Port), order.Concat(processes).Distinct().ToList());
    }

    /// <summary>The process that listens on a port, on any address or the local one.</summary>
    public static Int32? Listener(Int32 port)
    {
        const Int32 ipv4 = 2, listeners = 3, rowSize = 24;
        var size = 0;
        _ = GetExtendedTcpTable(IntPtr.Zero, ref size, false, ipv4, listeners, 0);
        var table = Marshal.AllocHGlobal(size += 1024);

        try
        {
            if (GetExtendedTcpTable(table, ref size, false, ipv4, listeners, 0) != 0)
            {
                return null;
            }

            var count = Marshal.ReadInt32(table);

            for (var i = 0; i < count; i++)
            {
                // State, local address, local port in network order, remote ones, process.
                var row = table + 4 + (i * rowSize);
                var raw = Marshal.ReadInt32(row + 8);

                if ((((raw & 0xFF) << 8) | ((raw >> 8) & 0xFF)) == port)
                {
                    return Marshal.ReadInt32(row + 20);
                }
            }

            return null;
        }
        finally
        {
            Marshal.FreeHGlobal(table);
        }
    }

    [DllImport("iphlpapi.dll")]
    private static extern UInt32 GetExtendedTcpTable(IntPtr table, ref Int32 size, Boolean isSorted, Int32 family, Int32 kind, UInt32 reserved);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern UInt32 GetWindowThreadProcessId(IntPtr window, out Int32 processId);

    [DllImport("user32.dll")]
    private static extern Boolean EnumWindows(EnumWindowsCallback callback, IntPtr parameter);

    [DllImport("user32.dll")]
    private static extern Boolean IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr window, UInt32 command);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern Int32 GetWindowLong(IntPtr window, Int32 index);

    private delegate Boolean EnumWindowsCallback(IntPtr window, IntPtr parameter);
}

public enum ApiState
{
    Ready,
    NoEuroScope,

    /// <summary>EuroScope is open, but CoFrance doesn't listen.</summary>
    NoApi,
    OtherProgram,

    /// <summary>Another EuroScope than the one in use.</summary>
    OtherWindow,
}
