#nullable enable

namespace Ares;

public sealed partial class SpeechForm : Form
{
    private System.ComponentModel.IContainer? components;
    private Button _speakButton = null!;
    private TextBox _inputBox = null!;
    private Label _inputLabel = null!;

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
        ModuleTheme theme = ModuleTheme.Load();

        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 80);
        Text = "Ares - Ares Mówi";
        Icon = new Icon("logo64.ico");
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        BackColor = theme.BackColor;
        ForeColor = theme.FontColor;
        if (theme.UseDarkTitleBar)
        {
            ModuleDarkTitleBar.Set(Handle, true);
        }

        _inputLabel = new Label
        {
            Location = new Point(5, 6),
            Size = new Size(295, 30),
            Font = new Font("Consolas", 11),
            Text = "Tu wpisz co mam powiedzieć: ",
            ForeColor = theme.ElementFontColor,
        };

        _speakButton = new Button
        {
            Location = new Point(305, 5),
            Size = new Size(90, 25),
            Font = new Font("Consolas", 11),
            Text = "Powiedz",
            UseVisualStyleBackColor = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        _speakButton.Click += OnSpeakClick;

        _inputBox = new TextBox
        {
            Location = new Point(5, 40),
            Size = new Size(390, 25),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };

        Controls.Add(_inputLabel);
        Controls.Add(_speakButton);
        Controls.Add(_inputBox);
    }
}
