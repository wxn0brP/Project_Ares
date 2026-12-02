using System.Diagnostics;

namespace Ares;

internal static class UpdateService
{
    public static bool CheckInstallAndUpdate()
    {
        if (!CheckInstall())
        {
            return false;
        }

        return Update();
    }

    public static bool CheckInstall()
    {
        try
        {
            if (!File.Exists(AppPaths.InstalledMarker))
            {
                InstallForm.ShowWindow();
                return false;
            }

            try
            {
                CheckFiles();
            }
            catch
            {
                // A damaged local installation should still allow the application to open.
            }

            return true;
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception.ToString(), "check Install Ares");
            return false;
        }
    }

    public static bool Update(bool openLauncher = true)
    {
        if (!NetworkService.IsNetworkAvailable())
        {
            return true;
        }

        try
        {
            if (TryUpdateLibrary(openLauncher))
            {
                return false;
            }

            ModuleService.UpdateModules();
            ModuleService.UpdateTemplates();
            ModuleService.UpdateLanguages();
            ModuleService.InstallAddons();
        }
        catch
        {
            // Updates are best effort.
        }

        return true;
    }

    public static void CheckFiles()
    {
        EnsureDirectory(AppPaths.ModulesDirectory);
        EnsureDirectory(AppPaths.TemplatesDirectory);
        EnsureDirectory(AppPaths.LogoDirectory);
        EnsureDirectory(AppPaths.LanguagesDirectory);
        EnsureDirectory(AppPaths.DataDirectory);
        EnsureDirectory(AppPaths.ScriptsDirectory);

        try
        {
            if (!File.Exists(AppPaths.RandomFile))
            {
                File.WriteAllText(AppPaths.RandomFile, "0");
            }
        }
        catch
        {
            // Ignore a locked random file.
        }

        if (!File.Exists(AppPaths.LauncherScript))
        {
            ShellIntegration.CreateLauncherScript();
        }

        if (!NetworkService.PingUrl())
        {
            return;
        }

        string[] requiredFiles = NetworkService
            .DownloadString(AppConfig.Url + "Ares/files.txt")
            .Split('\n')
            .Select(file => file.Trim())
            .Where(file => !string.IsNullOrEmpty(file))
            .ToArray();

        HashSet<string> localFiles = Directory
            .GetFiles("./")
            .Select(path => Path.GetFileName(path))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (string file in requiredFiles)
        {
            if (localFiles.Contains(file))
            {
                continue;
            }

            try
            {
                NetworkService.DownloadFile(AppConfig.Url + "Ares/" + file, file);
            }
            catch
            {
                // Ignore a single missing dependency.
            }
        }

        foreach (string module in Directory.GetFiles(AppPaths.ModulesDirectory, "*.dll"))
        {
            File.Move(module, Path.ChangeExtension(module, ".ares"), true);
        }

        string[] bannedModules = NetworkService
            .DownloadString(AppConfig.Url + "Ares/baned.txt")
            .Split('\n')
            .Select(module => module.Trim())
            .Where(module => !string.IsNullOrEmpty(module))
            .ToArray();

        foreach (string localModule in ModuleService.GetModules())
        {
            if (bannedModules.Contains(ModuleService.GetName(localModule), StringComparer.Ordinal))
            {
                File.Delete(AppPaths.ModuleFile(localModule));
            }
        }
    }

    private static bool TryUpdateLibrary(bool openLauncher)
    {
        string remoteVersion;
        try
        {
            remoteVersion = NetworkService
                .DownloadString(AppConfig.Url + "Ares/v.txt")
                .Trim();
        }
        catch
        {
            return false;
        }

        if (!VersionComparer.IsOlder(AppConfig.Version, remoteVersion))
        {
            return false;
        }

        try
        {
            string libraryUrl = NetworkService
                .DownloadString(AppConfig.ConfigDomain + "lib.txt")
                .Trim();
            const string temporaryLibrary = "Ares_lib2.dll";

            NetworkService.DownloadFile(libraryUrl, temporaryLibrary);
            Thread.Sleep(50);

            if (File.Exists(AppPaths.LibraryFile))
            {
                File.Delete(AppPaths.LibraryFile);
            }

            File.Move(temporaryLibrary, AppPaths.LibraryFile);
            Thread.Sleep(100);

            if (openLauncher)
            {
                Process.Start(AppPaths.LauncherFile);
            }

            Application.Exit();
            Environment.Exit(1);
            return true;
        }
        catch
        {
            return true;
        }
    }

    private static void EnsureDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }
}
