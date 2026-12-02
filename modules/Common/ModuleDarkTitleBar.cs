using System.Runtime.InteropServices;

namespace Ares;

internal static class ModuleDarkTitleBar
{
    private const int ImmersiveDarkModeBefore20H1 = 19;
    private const int ImmersiveDarkMode = 20;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attribute,
        ref int attributeValue,
        int attributeSize
    );

    public static bool Set(IntPtr handle, bool enabled)
    {
        if (!IsWindows10OrGreater(17763))
        {
            return false;
        }

        int attribute = IsWindows10OrGreater(18985)
            ? ImmersiveDarkMode
            : ImmersiveDarkModeBefore20H1;

        int value = enabled ? 1 : 0;
        return DwmSetWindowAttribute(handle, attribute, ref value, sizeof(int)) == 0;
    }

    private static bool IsWindows10OrGreater(int build = -1)
    {
        return Environment.OSVersion.Version.Major >= 10
            && Environment.OSVersion.Version.Build >= build;
    }
}
