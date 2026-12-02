using System.Diagnostics;

namespace Ares;

internal static class SingleInstanceGuard
{
    public static bool IsFirstInstance()
    {
        if (Debugger.IsAttached)
        {
            return true;
        }

        if (Process.GetProcessesByName("Ares_Launcher").Length <= 1)
        {
            return true;
        }

        string previous = File.Exists(AppPaths.RandomFile)
            ? File.ReadAllText(AppPaths.RandomFile)
            : string.Empty;

        Random random = new();
        string value;
        do
        {
            value = random.Next(0, random.Next(100, 1000)).ToString();
        }
        while (value == previous);

        File.WriteAllText(AppPaths.RandomFile, value);
        return false;
    }
}
