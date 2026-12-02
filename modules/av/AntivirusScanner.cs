using System.Diagnostics;
using System.Management;

namespace Ares;

internal sealed class AntivirusScanner
{
    private readonly string _defenderPath;

    public AntivirusScanner(string defenderPath)
    {
        if (!File.Exists(defenderPath))
        {
            throw new FileNotFoundException("Windows Defender executable was not found.", defenderPath);
        }

        _defenderPath = new FileInfo(defenderPath).FullName;
    }

    /// <summary>
    /// Scans a file. Returns 0 clean, 1 threat, 2 missing, 3 error, 4 timeout, 5 too large.
    /// </summary>
    public int Scan(string file, int timeoutInMilliseconds = 0)
    {
        if (!File.Exists(file))
        {
            return 2;
        }

        FileInfo fileInfo = new(file);
        if (fileInfo.Length > 200 * 1024 * 1024)
        {
            return 5;
        }

        int timeout = timeoutInMilliseconds;
        if (timeout < 5_000)
        {
            timeout = (int)fileInfo.Length + 5_000;
        }

        using Process process = new()
        {
            StartInfo = new ProcessStartInfo(_defenderPath)
            {
                Arguments = $"-Scan -ScanType 3 -File \"{fileInfo.FullName}\" -DisableRemediation",
                CreateNoWindow = true,
                ErrorDialog = false,
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = false,
            },
        };

        process.Start();
        process.WaitForExit(timeout);
        if (!process.HasExited)
        {
            process.Kill();
            return 4;
        }

        return process.ExitCode switch
        {
            0 => 0,
            2 => 1,
            _ => 3,
        };
    }

    public static bool IsAnotherAntivirusPresent()
    {
        if (Environment.OSVersion.Version.Major < 10)
        {
            return false;
        }

        try
        {
            string path = $@"\\{Environment.MachineName}\root\SecurityCenter2";
            using ManagementObjectSearcher searcher = new(
                path,
                "SELECT * FROM AntivirusProduct"
            );
            string[] names = searcher
                .Get()
                .Cast<ManagementObject>()
                .Select(item => (string?)item.GetPropertyValue("displayName") ?? string.Empty)
                .ToArray();

            bool onlyDefender =
                names.Length == 0
                || (names.Length == 1 && names.Contains("Windows Defender"));
            return !onlyDefender;
        }
        catch
        {
            return true;
        }
    }
}
