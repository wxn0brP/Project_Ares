using System.Diagnostics;

namespace Ares;

internal sealed class AdsForm : Form
{
    public static void Display(int width, int height, string url)
    {
        FormRunner.Run(() => new AdsForm(width, height, url));
    }

    public AdsForm(int width, int height, string url)
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(width, height);
        Text = "Ares - " + LanguageService.Get("reklama");
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        WebBrowser browser = new()
        {
            Location = new Point(0, 0),
            Size = new Size(width, height),
            ScrollBarsEnabled = false,
        };
        browser.Navigate(url);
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
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
            }
        );
    }
}
