using System.Net;
using System.Net.NetworkInformation;

namespace Ares;

internal static class NetworkService
{
    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
    };

    public static void DownloadFile(string url, string path)
    {
        using HttpResponseMessage response = Client.Send(
            new HttpRequestMessage(HttpMethod.Get, url),
            HttpCompletionOption.ResponseHeadersRead
        );
        response.EnsureSuccessStatusCode();

        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        using Stream content = response.Content.ReadAsStream();
        using FileStream file = File.Create(path);
        content.CopyTo(file);
    }

    public static string DownloadString(string url)
    {
        using HttpResponseMessage response = Client.Send(new HttpRequestMessage(HttpMethod.Get, url));
        response.EnsureSuccessStatusCode();
        using Stream content = response.Content.ReadAsStream();
        using StreamReader reader = new(content);
        return reader.ReadToEnd();
    }

    public static bool Ping(string host)
    {
        try
        {
            using Ping pinger = new();
            PingReply reply = pinger.Send(host, 3000);
            return reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }

    public static bool PingUrl(bool showMessage = false)
    {
        if (Ping(AppConfig.Domain))
        {
            return true;
        }

        if (showMessage)
        {
            MessageBox.Show("Nie można połączyć się z serwerem. Sprawdź połączenie z internetem.");
        }

        return false;
    }

    public static bool IsNetworkAvailable() => NetworkInterface.GetIsNetworkAvailable();
}
