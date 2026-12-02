namespace Ares;

internal static class FatalErrorLogger
{
    private const string LogFile = "ares-error.log";

    public static void Log(Exception? exception)
    {
        try
        {
            File.AppendAllText(
                LogFile,
                $"[{DateTime.Now:O}] {exception}{Environment.NewLine}{Environment.NewLine}"
            );
        }
        catch
        {
            // Logging must never throw.
        }
    }
}
