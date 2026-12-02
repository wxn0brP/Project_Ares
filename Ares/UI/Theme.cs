using System.Drawing;
using System.Text.Json;

namespace Ares;

internal sealed class Theme
{
    private static Theme? _current;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static Theme Current => _current ??= Load();

    public Color BackColor { get; private init; } = ColorTranslator.FromHtml("#222222");
    public Color ForeColor { get; private init; } = ColorTranslator.FromHtml("#aaaaaa");
    public Color ElementBackColor { get; private init; } = ColorTranslator.FromHtml("#333333");
    public Color ElementFontColor { get; private init; } = ColorTranslator.FromHtml("#aaaaaa");
    public bool UseDarkTitleBar { get; private init; } = true;

    public static Theme Reload()
    {
        _current = Load();
        return _current;
    }

    public static Theme Load()
    {
        if (!File.Exists(AppPaths.ConfigFile))
        {
            return new Theme();
        }

        try
        {
            string json = File.ReadAllText(AppPaths.ConfigFile);
            ThemeDto? dto = JsonSerializer.Deserialize<ThemeDto>(json, SerializerOptions);
            return dto is null ? new Theme() : FromDto(dto);
        }
        catch
        {
            return new Theme();
        }
    }

    public void Apply(Form form)
    {
        form.BackColor = BackColor;
        form.ForeColor = ForeColor;
        DarkTitleBar.Set(form.Handle, UseDarkTitleBar);
    }

    public static Color ParseColor(string? value, Color fallback)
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

    private static Theme FromDto(ThemeDto dto)
    {
        Theme defaults = new();
        return new Theme
        {
            BackColor = ParseColor(dto.BackColor, defaults.BackColor),
            ForeColor = ParseColor(dto.FontColor, defaults.ForeColor),
            ElementBackColor = ParseColor(dto.ElementBackColor, defaults.ElementBackColor),
            ElementFontColor = ParseColor(dto.ElementFontColor, defaults.ElementFontColor),
            UseDarkTitleBar = !bool.TryParse(dto.BlackTitle, out bool blackTitle) || blackTitle,
        };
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
