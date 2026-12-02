namespace Ares;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, eventArgs) =>
            FatalErrorLogger.Log(eventArgs.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, eventArgs) =>
            FatalErrorLogger.Log(eventArgs.ExceptionObject as Exception);

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        string meta;
        if (args.Length == 0)
        {
            if (!File.Exists(AppPaths.MetaFile))
            {
                File.WriteAllText(AppPaths.MetaFile, string.Empty);
            }

            meta = File.ReadAllText(AppPaths.MetaFile).Replace(" ", "/;/");
        }
        else
        {
            meta = string.Join("/;/", args);
        }

        new AppEntryPoint().Init(meta);
    }
}

/// <summary>
/// Entry point used by the launcher when the application is loaded as a library.
/// </summary>
public sealed class AppEntryPoint
{
    public void Init(string plusParams)
    {
        AppBootstrap.Initialize(plusParams);
    }
}
