namespace Ares;

internal sealed class TemplateSelectionForm : Form
{
    private readonly ListBox _templates;

    public string SelectedTemplate { get; private set; } = string.Empty;

    public static string Show(string moduleName, string[] options)
    {
        using TemplateSelectionForm form = new(moduleName, options);
        return form.ShowDialog() == DialogResult.OK ? form.SelectedTemplate : string.Empty;
    }

    public TemplateSelectionForm(string moduleName, string[] options)
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 170);
        Text = "Ares - " + moduleName;
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        Label prompt = new()
        {
            Location = new Point(5, 7),
            Size = new Size(295, 25),
            Font = new Font("Consolas", 11),
            Text = "Jaki szablon chcesz odpalić?",
            ForeColor = theme.ElementFontColor,
        };

        Button confirm = new()
        {
            Location = new Point(300, 5),
            Size = new Size(95, 25),
            Font = new Font("Consolas", 11),
            Text = "ok",
            UseVisualStyleBackColor = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        confirm.Click += (_, _) => Confirm();

        _templates = new ListBox
        {
            Location = new Point(5, 35),
            Size = new Size(390, 130),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };
        _templates.Items.AddRange(options);

        Controls.Add(prompt);
        Controls.Add(confirm);
        Controls.Add(_templates);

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
        string? selected = _templates.GetItemText(_templates.SelectedItem);
        if (!string.IsNullOrWhiteSpace(selected))
        {
            SelectedTemplate = selected;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
