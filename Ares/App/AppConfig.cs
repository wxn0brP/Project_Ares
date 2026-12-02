namespace Ares;

internal static class AppConfig
{
    public const string ConfigDomain = "https://aresconfig.ct8.pl/";
    public const string Version = "0.2.6.1";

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
}
