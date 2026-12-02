using System.Reflection;
using System.Text.Json;
using Jint;

namespace Ares;

/// <summary>
/// Optional JavaScript template bridge shared by modules that support szablony.
/// </summary>
internal static class TemplateSupport
{
    public static string[] Load(string module, string displayName)
    {
        try
        {
            Assembly? library = FindLibrary();
            Type? service = library?.GetType("Ares.TemplateService");
            MethodInfo? load = service?.GetMethod("Load");
            if (load is null)
            {
                return ["true"];
            }

            return (string[])load.Invoke(null, [module, displayName])!;
        }
        catch
        {
            return ["true"];
        }
    }

    public static Engine? CreateEngine()
    {
        try
        {
            Assembly? library = FindLibrary();
            Type? service = library?.GetType("Ares.TemplateService");
            MethodInfo? createEngine = service?.GetMethod("CreateEngine");
            return createEngine?.Invoke(null, null) as Engine;
        }
        catch
        {
            return null;
        }
    }

    public static ModuleTheme? ParseConfig(string configLine)
    {
        try
        {
            Assembly? library = FindLibrary();
            Type? service = library?.GetType("Ares.TemplateService");
            MethodInfo? parse = service?.GetMethod("ParseConfigJson");
            if (parse is null)
            {
                return null;
            }

            string json = (string)parse.Invoke(null, [configLine])!;
            TemplateThemeDto? dto = JsonSerializer.Deserialize<TemplateThemeDto>(json);
            return dto is null
                ? null
                : ModuleTheme.Create(
                    dto.BackColor,
                    dto.FontColor,
                    dto.ElementBackColor,
                    dto.ElementFontColor,
                    dto.UseDarkTitleBar
                );
        }
        catch
        {
            return null;
        }
    }

    private static Assembly? FindLibrary()
    {
        Assembly? library = AppDomain
            .CurrentDomain.GetAssemblies()
            .FirstOrDefault(assembly => assembly.GetName().Name == "Ares_lib");

        if (library is null && File.Exists("./Ares_lib.dll"))
        {
            library = Assembly.Load(File.ReadAllBytes("./Ares_lib.dll"));
        }

        return library;
    }

    private sealed class TemplateThemeDto
    {
        public string BackColor { get; set; } = "#222222";
        public string FontColor { get; set; } = "#aaaaaa";
        public string ElementBackColor { get; set; } = "#333333";
        public string ElementFontColor { get; set; } = "#aaaaaa";
        public bool UseDarkTitleBar { get; set; } = true;
    }
}
