namespace Ares;

internal static class AppBootstrap
{
    private static readonly System.Timers.Timer MemoryTimer = new();

    public static void Initialize(string plusParams)
    {
        try
        {
            Start(plusParams);
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception.ToString(), "Start");
        }
    }

    public static void Start(string plusParams)
    {
        if (MemoryGuard.CheckAndExitIfOverLimit())
        {
            return;
        }

        MemoryTimer.Interval = 10_000;
        MemoryTimer.Elapsed += (_, _) => MemoryGuard.CheckAndExitIfOverLimit();
        MemoryTimer.AutoReset = true;
        MemoryTimer.Enabled = true;

        AppConfig.Initialize();

        string[] args = plusParams.Split("/;/");
        if (TryStartModuleFromPath(args))
        {
            return;
        }

        if (ArgumentRouter.Handle(args))
        {
            Run();
        }
    }

    public static void Run()
    {
        if (!UpdateService.CheckInstallAndUpdate())
        {
            return;
        }

        try
        {
            if (!SingleInstanceGuard.IsFirstInstance())
            {
                return;
            }
        }
        catch
        {
            ErrorReporter.Report("Single instance check failed", "SingleInstanceGuard");
            return;
        }

        if (MemoryGuard.CheckAndExitIfOverLimit())
        {
            return;
        }

        LanguageService.Initialize();
        ReputationService.Initialize();
        ProService.Initialize();

        FormRunner.RunAndWait(() => new MainForm());
    }

    private static bool TryStartModuleFromPath(string[] args)
    {
        if (args.Length != 1)
        {
            return false;
        }

        string path = args[0];
        if (!File.Exists(path))
        {
            return false;
        }

        string extension = Path.GetExtension(path);
        if (!extension.Contains(".ares", StringComparison.OrdinalIgnoreCase)
            && !extension.Contains(".dll", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        string moduleName = Path.GetFileNameWithoutExtension(path);
        string target = AppPaths.ModuleFile(moduleName);
        if (!File.Exists(target))
        {
            File.Move(path, target);
        }

        ModuleService.StartModule(moduleName);
        return true;
    }
}
