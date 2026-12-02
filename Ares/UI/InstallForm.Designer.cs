#nullable enable

namespace Ares;

internal sealed partial class InstallForm
{
    private System.ComponentModel.IContainer? components;
    private PictureBox _logoBox = null!;
    private Button _okButton = null!;
    private ProgressBar _progressBar = null!;
    private Label _progressLabel = null!;
    private WebBrowser _browser = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(410, 160);
        Text = "Ares - Installer";
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Theme.Current.Apply(this);
    }

    private void RenderWelcome()
    {
        Controls.Clear();
        ClientSize = new Size(615, 80);

        _logoBox = new PictureBox
        {
            Name = "logo",
            Location = new Point(15, 5),
            Size = new Size(65, 65),
        };
        try
        {
            _logoBox.Load(AppConfig.Url + "Ares/logo64.ico");
        }
        catch
        {
            // The remote logo is optional.
        }

        _okButton = CreateButton("Install in PC", new Point(105, 5), new Size(250, 60), 12);
        _okButton.Name = "okB";
        _okButton.Click += (_, _) => Advance();

        Button customDirectoryButton = CreateButton(
            "Install in...",
            new Point(360, 5),
            new Size(250, 60),
            12
        );
        customDirectoryButton.Click += (_, _) => ChooseDirectory();

        Controls.Add(_logoBox);
        Controls.Add(_okButton);
        Controls.Add(customDirectoryButton);
    }

    private void RenderLicense()
    {
        Controls.Clear();
        const int width = 500;
        const int height = 300;
        const int buttonHeight = 50;
        ClientSize = new Size(width, height + buttonHeight);

        _browser = new WebBrowser
        {
            Location = new Point(0, 0),
            Size = new Size(width, height),
            ScrollBarsEnabled = true,
        };

        string licensePath = Path.Combine(AppContext.BaseDirectory, "license.html");
        if (File.Exists(licensePath))
        {
            _browser.Navigate(new Uri(licensePath).AbsoluteUri);
        }
        else
        {
            _browser.DocumentText =
                "<html><head><meta charset=\"UTF-8\"></head><body>"
                + "<p>Regulamin jest dostępny w repozytorium projektu.</p>"
                + "</body></html>";
        }

        _browser.Navigating += (_, args) => args.Cancel = true;

        Button disagreeButton = CreateButton(
            "I disagree",
            new Point(5, height + 5),
            new Size(200, 40),
            12
        );
        disagreeButton.Click += (_, _) => Close();

        _okButton = CreateButton(
            "I agree",
            new Point(width - 205, height + 5),
            new Size(200, 40),
            12
        );
        _okButton.Name = "okB";
        _okButton.Click += (_, _) => Advance();

        Controls.Add(_browser);
        Controls.Add(disagreeButton);
        Controls.Add(_okButton);
    }

    private void RenderProgress()
    {
        Theme theme = Theme.Current;

        Controls.Clear();
        ClientSize = new Size(430, 120);

        _progressBar = new ProgressBar
        {
            Location = new Point(5, 5),
            Size = new Size(420, 30),
            Maximum = 100,
            Minimum = 0,
            Value = 0,
        };

        _okButton = CreateButton("OK", new Point(5, 85), new Size(150, 30), 11);
        _okButton.Name = "okB";
        _okButton.Enabled = false;
        _okButton.Click += (_, _) => Advance();

        _progressLabel = new Label
        {
            Location = new Point(5, 50),
            Size = new Size(420, 30),
            Font = new Font("Consolas", 11),
            Text = "(Progres)",
            ForeColor = theme.ElementFontColor,
        };

        Controls.Add(_progressBar);
        Controls.Add(_okButton);
        Controls.Add(_progressLabel);
    }

    private Button CreateButton(string text, Point location, Size size, int fontSize)
    {
        Theme theme = Theme.Current;
        Button button = new()
        {
            Location = location,
            Size = size,
            Font = new Font("Consolas", fontSize),
            Text = text,
            UseVisualStyleBackColor = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        return button;
    }
}
