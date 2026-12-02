using System.Diagnostics;

namespace Ares;

internal static class InstallService
{
    public static void CopyFile(string source, string destination)
    {
        if (File.Exists(destination))
        {
            File.Delete(destination);
        }

        File.Copy(source, destination);
    }

    public static void MoveFile(string source, string destination)
    {
        if (!File.Exists(source) || File.Exists(destination))
        {
            return;
        }

        try
        {
            File.Move(source, destination);
        }
        catch
        {
            // Ignore a failed move.
        }
    }

    public static void EnsureDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }

    public static void CreateDesktopShortcut(string desktopDirectory, string installRoot)
    {
        string appDirectory = installRoot + "Ares";
        string scriptPath = appDirectory + "\\short.vbs";

        string script =
            "Set oWS = WScript.CreateObject(\"WScript.Shell\")\n"
            + "sLinkFile = \""
            + desktopDirectory
            + "Ares.lnk\"\n"
            + "Set oLink = oWS.CreateShortcut(sLinkFile)\n"
            + "oLink.TargetPath = \""
            + appDirectory
            + "\\Ares_Launcher.exe\"\n"
            + "oLink.WorkingDirectory = \""
            + appDirectory
            + "\"\n"
            + "oLink.Description = \"Ares\"\n"
            + "oLink.Save";

        File.WriteAllText(scriptPath, script);

        using Process process = new()
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "cscript",
                Arguments = scriptPath,
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = false,
                CreateNoWindow = true,
            },
        };

        process.Start();
        process.WaitForExit();
        File.Delete(scriptPath);
    }
}
