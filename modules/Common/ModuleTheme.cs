using System.Drawing;
using System.Text.Json;

namespace Ares;

/// <summary>
/// Theme shared by all Ares modules. Reads the host application config.json.
/// </summary>
internal sealed class ModuleTheme
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public Color BackColor { get; init; } = ColorTranslator.FromHtml("#222222");
    public Color FontColor { get; init; } = ColorTranslator.FromHtml("#aaaaaa");
    public Color ElementBackColor { get; init; } = ColorTranslator.FromHtml("#333333");
    public Color ElementFontColor { get; init; } = ColorTranslator.FromHtml("#aaaaaa");
    public bool UseDarkTitleBar { get; init; } = true;

    public static ModuleTheme Load()
    {
        try
        {
            if (!File.Exists("config.json"))
            {
                return new ModuleTheme();
            }

            ThemeDto? dto = JsonSerializer.Deserialize<ThemeDto>(
                File.ReadAllText("config.json"),
                SerializerOptions
            );
            if (dto is null)
            {
                return new ModuleTheme();
            }

            ModuleTheme defaults = new();
            return new ModuleTheme
            {
                BackColor = ParseColor(dto.BackColor, defaults.BackColor),
                FontColor = ParseColor(dto.FontColor, defaults.FontColor),
                ElementBackColor = ParseColor(dto.ElementBackColor, defaults.ElementBackColor),
                ElementFontColor = ParseColor(dto.ElementFontColor, defaults.ElementFontColor),
                UseDarkTitleBar = !bool.TryParse(dto.BlackTitle, out bool dark) || dark,
            };
        }
        catch
        {
            return new ModuleTheme();
        }
    }

    public static ModuleTheme Create(
        string backColor,
        string fontColor,
        string elementBackColor,
        string elementFontColor,
        bool useDarkTitleBar
    )
    {
        ModuleTheme defaults = new();
        return new ModuleTheme
        {
            BackColor = ParseColor(backColor, defaults.BackColor),
            FontColor = ParseColor(fontColor, defaults.FontColor),
            ElementBackColor = ParseColor(elementBackColor, defaults.ElementBackColor),
            ElementFontColor = ParseColor(elementFontColor, defaults.ElementFontColor),
            UseDarkTitleBar = useDarkTitleBar,
        };
    }

    public void Apply(Form form)
    {
        form.BackColor = BackColor;
        form.ForeColor = FontColor;
        ModuleDarkTitleBar.Set(form.Handle, UseDarkTitleBar);
    }

    private static Color ParseColor(string? value, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        try
        {
            return ColorTranslator.FromHtml(value);
        }
        catch
        {
            return fallback;
        }
    }

    private sealed class ThemeDto
    {
        public string? BackColor { get; set; }
        public string? FontColor { get; set; }
        public string? ElementBackColor { get; set; }
        public string? ElementFontColor { get; set; }
        public string? BlackTitle { get; set; }
    }
}
