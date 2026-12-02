namespace Ares;

public sealed class ScriptNetwork
{
    public void DownloadFile(string url, string path) => NetworkService.DownloadFile(url, path);

    public string DownloadString(string url) => NetworkService.DownloadString(url);

    public bool Ping(string host) => NetworkService.Ping(host);
}

public sealed class ScriptModules
{
    public string[] List() => ModuleService.GetModules();

    public void Run(string name) => ModuleService.StartModule(name);
}

public sealed class ScriptLanguage
{
    public string Get(string word) => LanguageService.Get(word);
}

public sealed class ScriptConfig
{
    public string Url => AppConfig.Url;

    public string Version => AppConfig.Version;

    public bool Pro => ProService.IsLoggedIn;
}
