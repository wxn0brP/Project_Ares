namespace Ares;

internal static class MemoryGuard
{
    private const long MaxMemoryUsage = 104_857_600;

    public static bool CheckAndExitIfOverLimit()
    {
        if (GC.GetTotalMemory(true) <= MaxMemoryUsage)
        {
            return false;
        }

        MessageBox.Show("RAM is eat");
        Application.Exit();
        Environment.Exit(0);
        return true;
    }
}
