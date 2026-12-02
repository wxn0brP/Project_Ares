using Microsoft.Win32;

namespace Ares;

internal static class ShellIntegration
{
    public static void CreateLauncherScript()
    {
        string data =
            "Set WshShell = CreateObject(\"WScript.Shell\")\n"
            + "WshShell.CurrentDirectory = WshShell.ExpandEnvironmentStrings(\"%APPDATA%\") & \"\\Ares\"\n"
            + "WshShell.Run chr(34) & \"Ares_Launcher.exe\" & Chr(34), 0\n"
            + "Set WshShell = Nothing";
        File.WriteAllText(AppPaths.LauncherScript, data);
    }

    public static void RegisterAresExtension()
    {
        const string classesPath = "SOFTWARE\\Classes\\";
        const string extension = ".ares";

        if (Registry.CurrentUser.OpenSubKey(classesPath + extension, false) is not null)
        {
            return;
        }

        string aresDirectory =
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Ares";
        string launcherPath = aresDirectory + "\\Ares_Launcher.exe";
        if (!File.Exists(launcherPath))
        {
            return;
        }

        try
        {
            using RegistryKey extensionKey = Registry.CurrentUser.CreateSubKey(
                classesPath + extension
            );
            extensionKey.SetValue(string.Empty, "Projekt Ares - moduł");

            using RegistryKey commandKey = Registry.CurrentUser.CreateSubKey(
                classesPath + extension + "\\Shell\\Open\\command"
            );
            commandKey.SetValue(
                string.Empty,
                "\"" + launcherPath + "\" \"" + aresDirectory + "\" \"%L\""
            );

            using RegistryKey iconKey = Registry.CurrentUser.CreateSubKey(
                classesPath + extension + "\\DefaultIcon"
            );
            iconKey.SetValue(string.Empty, Directory.GetCurrentDirectory() + "\\logo.ico");
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception.ToString(), "Start");
        }
    }
}
