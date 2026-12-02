using System.Diagnostics;

namespace Ares;

internal sealed class InfoForm : Form
{
    public InfoForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 300);
        Text = "Ares - " + LanguageService.Get("informacje - wersja") + ": " + AppConfig.Version;
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        string newline = "<br />";
        string head =
            "<style>body{background-color:"
            + ColorToHtml(BackColor)
            + ";color:"
            + ColorToHtml(theme.ElementFontColor)
            + ";}a{color:"
            + ColorToHtml(theme.ElementFontColor)
            + ";}</style>";

        const string github = "https://github.com/wxn0brP/Project_Ares";
        string body =
            LanguageService.Get("autor")
            + ": <b>wxn0brP</b>"
            + newline
            + LanguageService.Get("współautorzy")
            + ":"
            + newline
            + "- "
            + LanguageService.Get("aplikacja")
            + ": <b>Kierownik</b>"
            + newline
            + "- "
            + LanguageService.Get("grafika")
            + ": <b>Siege</b>"
            + newline
            + "- "
            + LanguageService.Get("media")
            + ": <b>Slit</b>"
            + "<hr>"
            + LanguageService.Get("strona")
            + ": <a href="
            + AppConfig.Url
            + ">"
            + RemoveProtocol(AppConfig.Url)
            + "</a>"
            + newline
            + LanguageService.Get("blog")
            + ": <a href="
            + AppConfig.BlogUrl
            + ">"
            + RemoveProtocol(AppConfig.BlogUrl)
            + "</a>"
            + newline
            + LanguageService.Get("github")
            + ": <a href="
            + github
            + ">"
            + RemoveProtocol(github)
            + "</a>"
            + newline
            + LanguageService.Get("pełna lista osób")
            + ": <a href="
            + AppConfig.Url
            + "strona/?p=lista> -> link <- </a>";

        WebBrowser browser = new()
        {
            Location = new Point(0, 0),
            Size = new Size(ClientSize.Width, ClientSize.Height),
            ScrollBarsEnabled = false,
            DocumentText =
                "<!DOCTYPE html><html><head><meta charset=\"UTF-8\">"
                + head
                + "</head><body>"
                + body
                + "</body></html>",
        };
        browser.Navigating += OnNavigating;

        Controls.Add(browser);

        ResumeLayout(false);
    }

    private static void OnNavigating(object? sender, WebBrowserNavigatingEventArgs args)
    {
        args.Cancel = true;
        Process.Start(
            new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = "start " + args.Url,
            }
        );
    }

    private static string RemoveProtocol(string data)
    {
        return data.Replace("https", string.Empty)
            .Replace("http", string.Empty)
            .Replace("://", string.Empty);
    }

    private static string ColorToHtml(Color color)
    {
        return ColorTranslator.ToHtml(color);
    }
}
