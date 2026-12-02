namespace Ares;

internal sealed class LanguageSelectionForm : Form
{
    private readonly ListBox _languages;

    public string SelectedLanguage { get; private set; }

    public LanguageSelectionForm(string[] options)
    {
        SelectedLanguage = ResolveCurrentLanguage(options);
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 170);
        Text = "Ares - Language?";
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        Label prompt = new()
        {
            Location = new Point(5, 7),
            Size = new Size(295, 25),
            Font = new Font("Consolas", 11),
            Text = "Choose Language?",
            ForeColor = theme.ElementFontColor,
        };

        Button confirm = new()
        {
            Location = new Point(300, 5),
            Size = new Size(95, 25),
            Font = new Font("Consolas", 11),
            Text = "ok",
            UseVisualStyleBackColor = true,
            FlatStyle = FlatStyle.Flat,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatAppearance = { BorderSize = 0 },
        };
        confirm.Click += (_, _) => Confirm();

        _languages = new ListBox
        {
            Location = new Point(5, 35),
            Size = new Size(390, 130),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };
        _languages.Items.AddRange(options);

        Controls.Add(prompt);
        Controls.Add(confirm);
        Controls.Add(_languages);

        ResumeLayout(false);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Return)
        {
            Confirm();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Confirm()
    {
        string? selected = _languages.GetItemText(_languages.SelectedItem);
        if (!string.IsNullOrWhiteSpace(selected))
        {
            SelectedLanguage = selected;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private static string ResolveCurrentLanguage(string[] options)
    {
        string culture = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
        return options.Contains(culture, StringComparer.Ordinal) ? culture : "pl";
    }
}
