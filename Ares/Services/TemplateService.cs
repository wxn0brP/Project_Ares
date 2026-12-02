using System.Drawing;
using System.Text.Json;
using Jint;

namespace Ares;

public sealed record TemplateTheme(
    string BackColor,
    string FontColor,
    string ElementBackColor,
    string ElementFontColor,
    bool UseDarkTitleBar
);

/// <summary>
/// Loads optional JavaScript templates from the szablony directory.
/// </summary>
public static class TemplateService
{
    public static string[] Load(string module, string displayName)
    {
        string[] templates = GetTemplateFiles(module);
        if (templates.Length == 0)
        {
            return ["true"];
        }

        string[] options = new string[templates.Length + 1];
        options[0] = "bez szablonu";
        for (int i = 0; i < templates.Length; i++)
        {
            options[i + 1] = ModuleService.GetName(templates[i]);
        }

        string selected = TemplateSelectionForm.Show(displayName, options);
        if (string.IsNullOrEmpty(selected) || selected == "bez szablonu")
        {
            return ["true"];
        }

        foreach (string template in templates)
        {
            if (!ModuleService.GetName(template).StartsWith(selected, StringComparison.Ordinal))
            {
                continue;
            }

            string path = Path.Combine(AppPaths.TemplatesDirectory, template + ".js");
            return ["false", File.ReadAllText(path)];
        }

        return ["true"];
    }

    public static Engine CreateEngine()
    {
        Engine engine = new();
        engine.SetValue(
            "FromHtml",
            new Func<string, Color>(System.Drawing.ColorTranslator.FromHtml)
        );
        engine.SetValue("Size", new Func<string, Size>(ParseSize));
        engine.SetValue("imgImport", new Func<string, Image>(Image.FromFile));
        return engine;
    }

    public static string ParseConfigJson(string configLine)
    {
        TemplateTheme theme = ParseConfig(configLine);
        return JsonSerializer.Serialize(theme);
    }

    private static TemplateTheme ParseConfig(string configLine)
    {
        TemplateTheme defaults = new("#222222", "#aaaaaa", "#333333", "#aaaaaa", true);
        string[] parts = configLine.Replace("///", string.Empty).Split(' ');
        if (parts.Length != 5)
        {
            return defaults;
        }

        return new TemplateTheme(
            parts[0] == ";" ? defaults.BackColor : "#" + parts[0],
            parts[1] == ";" ? defaults.FontColor : "#" + parts[1],
            parts[2] == ";" ? defaults.ElementBackColor : "#" + parts[2],
            parts[3] == ";" ? defaults.ElementFontColor : "#" + parts[3],
            parts[4] == ";" ? defaults.UseDarkTitleBar : bool.TryParse(parts[4], out bool dark) && dark
        );
    }

    private static Size ParseSize(string value)
    {
        string[] parts = value.Split(',');
        return new Size(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private static string[] GetTemplateFiles(string module)
    {
        if (!Directory.Exists(AppPaths.TemplatesDirectory))
        {
            return [];
        }

        return Directory
            .GetFiles(AppPaths.TemplatesDirectory, module + "_*.js")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrEmpty(name))
            .Select(name => name!)
            .ToArray();
    }
}
