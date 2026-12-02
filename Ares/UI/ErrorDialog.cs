namespace Ares;

internal sealed class ErrorDialog : Form
{
    public string ErrorDetails { get; init; } = string.Empty;

    private readonly string _source;

    public ErrorDialog(string source, string displayText)
    {
        _source = source;
        InitializeComponent(displayText);
    }

    private void ShowDetails(object? sender, EventArgs args)
    {
        MessageBox.Show(
            ErrorDetails,
            "Ares - " + LanguageService.Get("Informacja deweloperska"),
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }

    private void InitializeComponent(string displayText)
    {
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(510, 140);
        Text = "Ares - " + LanguageService.Get("Błąd") + "!";
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        Theme theme = Theme.Current;
        theme.Apply(this);

        Label messageLabel = new()
        {
            Location = new Point(5, 5),
            Size = new Size(500, 75),
            Text = displayText,
            Font = new Font("Consolas", displayText.Contains('\n') ? 15 : 20),
            ForeColor = theme.ElementFontColor,
        };

        Label detailsLabel = new()
        {
            Location = new Point(5, 85),
            Size = new Size(500, 60),
            Font = new Font("Consolas", 11),
            Text = LanguageService.Get("Informacja deweloperska") + ":\n(" + _source + ")",
            ForeColor = theme.ElementFontColor,
        };
        detailsLabel.Click += ShowDetails;

        Controls.Add(messageLabel);
        Controls.Add(detailsLabel);

        ResumeLayout(false);
    }
}
