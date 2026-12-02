#nullable enable

using System.Drawing;

namespace Ares;

public sealed partial class KdForm : Form
{
    private System.ComponentModel.IContainer? components;
    private RadioButton _encodeRadio = null!;
    private RadioButton _decodeRadio = null!;
    private Button _confirmButton = null!;
    private TextBox _contentsBox = null!;
    private TextBox _resultBox = null!;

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
        ClientSize = new Size(770, 355);
        Text = "Ares - KD";
        Icon = new Icon("logo.ico");
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        BackColor = _theme.BackColor;
        ForeColor = _theme.FontColor;
        Color elementBackColor = _theme.ElementBackColor;
        Color elementFontColor = _theme.ElementFontColor;

        if (_theme.UseDarkTitleBar)
        {
            ModuleDarkTitleBar.Set(Handle, true);
        }

        _encodeRadio = new RadioButton
        {
            Location = new Point(10, 5),
            Size = new Size(90, 30),
            Text = "Koduj",
            Name = "k",
            Font = new Font("Consolas", 11),
            Checked = true,
        };
        _encodeRadio.CheckedChanged += OnModeChanged;
        _selectedMode = _encodeRadio;

        _decodeRadio = new RadioButton
        {
            Location = new Point(105, 5),
            Size = new Size(120, 30),
            Text = "DeKoduj",
            Name = "d",
            Font = new Font("Consolas", 11),
        };
        _decodeRadio.CheckedChanged += OnModeChanged;

        _confirmButton = new Button
        {
            Location = new Point(260, 5),
            Size = new Size(100, 25),
            Font = new Font("Consolas", 11),
            Text = "ok",
            UseVisualStyleBackColor = true,
            BackColor = elementBackColor,
            ForeColor = elementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        _confirmButton.Click += OnConfirmClick;

        _contentsBox = new TextBox
        {
            Location = new Point(5, 40),
            Size = new Size(760, 150),
            Font = new Font("Consolas", 11),
            PlaceholderText = "Treść/Ścieżka",
            AutoSize = false,
            Multiline = true,
            BackColor = elementBackColor,
            ForeColor = elementFontColor,
        };

        _resultBox = new TextBox
        {
            Location = new Point(5, 195),
            Size = new Size(760, 150),
            Font = new Font("Consolas", 11),
            PlaceholderText = "Wynik",
            AutoSize = false,
            Multiline = true,
            BackColor = elementBackColor,
            ForeColor = elementFontColor,
        };

        Controls.Add(_encodeRadio);
        Controls.Add(_decodeRadio);
        Controls.Add(_confirmButton);
        Controls.Add(_contentsBox);
        Controls.Add(_resultBox);

        InitializeTemplate();
    }
}
