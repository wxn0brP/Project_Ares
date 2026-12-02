using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection;

namespace Ares.Launcher;

internal static class Program
{
    private const string LibraryFile = "Ares_lib.dll";
    private const string EntryPointType = "Ares.AppEntryPoint";

    [STAThread]
    private static void Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (args.Length > 1 && Directory.Exists(args[0]))
        {
            Directory.SetCurrentDirectory(args[0]);
            args = args.Skip(1).ToArray();
        }

        if (InstallAres())
        {
            RunLibrary(LibraryFile, EntryPointType, string.Join("/;/", args));
        }
    }

    private static void RunLibrary(string path, string typeName, string plusParams = "")
    {
        if (!File.Exists(path))
        {
            MessageBox.Show(
                "Nie udało się odnaleźć pliku wymaganego w Projekcie Ares. Nazwa pliku: "
                    + path
            );
            return;
        }

        try
        {
            byte[] data = File.ReadAllBytes(path);
            Assembly assembly = Assembly.Load(data);
            Type type = assembly.GetType(typeName)
                ?? throw new InvalidOperationException("Get Type null");
            object? instance = Activator.CreateInstance(type);
            MethodInfo method = type.GetMethod("Init")
                ?? throw new InvalidOperationException("Get Method null");

            method.Invoke(instance, [plusParams]);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Wystąpił problem!\n\ninformacja developerska:\n" + exception
            );
        }
    }

    private static bool InstallAres()
    {
        if (File.Exists(LibraryFile))
        {
            return true;
        }

        if (!Ping("ct8.pl"))
        {
            MessageBox.Show("Aby zainstalować Projekt Ares połącz się z Internetem!");
            return false;
        }

        string libraryUrl = DownloadString("https://aresconfig.ct8.pl/lib.txt").Trim();
        DownloadFile(libraryUrl, LibraryFile);
        RunLibrary(LibraryFile, EntryPointType);

        if (File.Exists(LibraryFile) && !File.Exists("instaled.txt"))
        {
            File.Delete(LibraryFile);
        }

        return false;
    }

    private static void DownloadFile(string url, string path)
    {
        using HttpClient client = new();
        using HttpResponseMessage response = client.Send(
            new HttpRequestMessage(HttpMethod.Get, url),
            HttpCompletionOption.ResponseHeadersRead
        );
        response.EnsureSuccessStatusCode();

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        using Stream content = response.Content.ReadAsStream();
        using FileStream file = File.Create(path);
        content.CopyTo(file);
    }

    private static string DownloadString(string url)
    {
        using HttpClient client = new();
        using HttpResponseMessage response = client.Send(new HttpRequestMessage(HttpMethod.Get, url));
        response.EnsureSuccessStatusCode();
        using Stream content = response.Content.ReadAsStream();
        using StreamReader reader = new(content);
        return reader.ReadToEnd();
    }

    private static bool Ping(string host)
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
}
