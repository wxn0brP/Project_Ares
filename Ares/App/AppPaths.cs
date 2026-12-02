namespace Ares;

internal static class AppPaths
{
    public const string MetaFile = "meta.txt";
    public const string ConfigFile = "config.json";
    public const string InstalledMarker = "instaled.txt";
    public const string RandomFile = "random.txt";
    public const string DeveloperMarker = "mod.txt";

    public const string ModulesDirectory = "modules";
    public const string TemplatesDirectory = "szablony";
    public const string LanguagesDirectory = "lang";
    public const string DataDirectory = "dane";
    public const string LogoDirectory = "logo";
    public const string ScriptsDirectory = "js";

    public const string LogoFile = "logo.ico";
    public const string Logo64File = "logo64.ico";
    public const string LibraryFile = "Ares_lib.dll";
    public const string LauncherFile = "Ares_Launcher.exe";
    public const string LauncherScript = "Ares.vbs";

    public static string ModuleFile(string name) => Path.Combine(ModulesDirectory, name + ".ares");

    public static string TemplateFile(string name) => Path.Combine(TemplatesDirectory, name + ".js");

    public static string LanguageFile(string name) => Path.Combine(LanguagesDirectory, name + ".json");

    public static string CurrentLanguageFile => Path.Combine(LanguagesDirectory, "cur_lang.txt");
}
