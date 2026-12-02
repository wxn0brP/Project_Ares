using System.Reflection;

namespace Ares;

internal static class AppConfig
{
    public const string ConfigDomain = "https://aresconfig.ct8.pl/";

    public static string Version { get; } = ReadVersion();

    public static string Protocol { get; private set; } = "https";
    public static string Domain { get; private set; } = "projektares.tk";

    public static string Url => $"{Protocol}://{Domain}/";
    public static string BlogUrl => $"{Protocol}://blog.{Domain}/";
    public static string ApiUrl => Url + "panel/api/";

    public static void Initialize()
    {
        try
        {
            string response = NetworkService.DownloadString(ConfigDomain + "domena.txt");
            string[] lines = response.Split('\n');
            if (lines.Length < 3)
            {
                return;
            }

            Protocol = lines[0].Trim();
            Domain = lines[1].Trim();
        }
        catch
        {
            // Keep the defaults when the remote configuration is unavailable.
        }
    }

    private static string ReadVersion()
    {
        string? version = typeof(AppConfig)
            .Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion;

        if (string.IsNullOrWhiteSpace(version))
        {
            return "0.0.0.0";
        }

        int metadataIndex = version.IndexOf('+');
        return metadataIndex < 0 ? version : version[..metadataIndex];
    }
}
