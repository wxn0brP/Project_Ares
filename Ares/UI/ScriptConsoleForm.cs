namespace Ares;

internal sealed class ScriptConsoleForm : Form
{
    private readonly TextBox _codeBox;
    private readonly Button _executeButton;
    private readonly Label _codeLabel;

    public ScriptConsoleForm()
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(600, 200);
        Text = "Ares - inAres";
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        _codeLabel = new Label
        {
            Location = new Point(5, 6),
            Size = new Size(295, 30),
            Font = new Font("Consolas", 11),
            Text = "Kod:",
            ForeColor = theme.ElementFontColor,
        };

        _executeButton = new Button
        {
            Location = new Point(495, 5),
            Size = new Size(100, 30),
            Font = new Font("Consolas", 11),
            Text = "Wykonaj",
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        _executeButton.Click += (_, _) => ExecuteCode();

        _codeBox = new TextBox
        {
            Location = new Point(5, 45),
            Size = new Size(590, 140),
            Font = new Font("Consolas", 10),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            AcceptsReturn = true,
            AcceptsTab = true,
            WordWrap = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };

        Controls.Add(_codeLabel);
        Controls.Add(_executeButton);
        Controls.Add(_codeBox);

        ResumeLayout(false);

        ScriptEngine.Initialize();
        ScriptEngine.Engine.SetValue("tObj", this);
    }

    private void ExecuteCode()
    {
        try
        {
            ScriptEngine.Execute(_codeBox.Text);
        }
        catch (Exception exception)
        {
            ErrorReporter.Report("Błąd wykonywania \n" + exception, "inAres");
        }
    }
}
