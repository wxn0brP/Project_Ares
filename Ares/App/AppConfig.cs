using System.Reflection;

namespace Ares;

internal static class AppConfig
{
    public const string Domain = "aresconfig.ct8.pl";
    public const string Url = "https://aresconfig.ct8.pl/";
    public const string ApiUrl = "https://aresconfig.ct8.pl/panel/api/";

    // The nightly workflow overrides InformationalVersion so the updater sees a newer version.
    public static string Version { get; } = ReadVersion();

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
