#nullable enable

namespace Ares;

public sealed partial class NumberSystemForm : Form
{
    private System.ComponentModel.IContainer? components;
    private TextBox _output16Box = null!;
    private TextBox _output10Box = null!;
    private TextBox _output8Box = null!;
    private TextBox _output2Box = null!;
    private TextBox _outputCustomBox = null!;
    private TextBox _customRadixBox = null!;

    private Button _buttonHex = null!;
    private Button _buttonDecimal = null!;
    private Button _buttonOctal = null!;
    private Button _buttonBinary = null!;
    private Button _buttonCustom = null!;

    private Button _button1 = null!;
    private Button _buttonBinaryDigit = null!;
    private Button _button3 = null!;
    private Button _button4 = null!;
    private Button _button5 = null!;
    private Button _button6 = null!;
    private Button _button7 = null!;
    private Button _buttonOctalDigit = null!;
    private Button _button9 = null!;
    private Button _button0 = null!;
    private Button _buttonA = null!;
    private Button _buttonB = null!;
    private Button _buttonC = null!;
    private Button _buttonD = null!;
    private Button _buttonE = null!;
    private Button _buttonF = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private Button CreateButton(int x, int y, string text, int width, int height)
    {
        Button button = new()
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = new Font("Consolas", 11),
            Text = text,
            UseVisualStyleBackColor = true,
            BackColor = _theme.ElementBackColor,
            ForeColor = _theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        return button;
    }

    private TextBox CreateTextBox(int x, int y, int width, int height)
    {
        return new TextBox
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = new Font("Consolas", 11),
            AutoSize = false,
            Multiline = true,
            BackColor = _theme.ElementBackColor,
            ForeColor = _theme.ElementFontColor,
            BorderStyle = BorderStyle.FixedSingle,
        };
    }

    private void InitializeComponent()
    {
        const int x = 120;
        const int y = 60;
        const int keyboardHeight = 250;
        const int row1Y = keyboardHeight;
        const int row1X = 5;
        const int row2Y = keyboardHeight + y + 5;
        const int row2X = 5 + x + 5;
        const int row3Y = keyboardHeight + 2 * y + 2 * 5;
        const int row3X = 5 + 2 * x + 2 * 5;
        const int row4Y = keyboardHeight + 3 * y + 3 * 5;
        const int row4X = 5 + 3 * x + 3 * 5;
        const int width = 5 + 4 * x + 4 * 5;

        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(width, row4Y + y + 5);
        Text = "Ares - konwerter systemów liczbowych";
        Icon = new Icon("logo.ico");
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        BackColor = _theme.BackColor;
        ForeColor = _theme.FontColor;
        if (_theme.UseDarkTitleBar)
        {
            ModuleDarkTitleBar.Set(Handle, true);
        }

        int outputWidth = (width - 10) / 2 - 5;
        int outputX = width / 2 + 5;
        int outputHeight = keyboardHeight / 5 - 10;
        int outputY = keyboardHeight / 5 - 5;

        _output16Box = CreateTextBox(5, 5, outputWidth, outputHeight);
        _output16Box.Enter += OnInputChanged;
        Controls.Add(_output16Box);

        _buttonHex = CreateButton(outputX, 5, "HEX/16", outputWidth, outputHeight);
        _buttonHex.Click += OnHexClick;
        Controls.Add(_buttonHex);

        _output10Box = CreateTextBox(5, outputY + 2 * 5, outputWidth, outputHeight);
        _output10Box.Enter += OnInputChanged;
        Controls.Add(_output10Box);

        _buttonDecimal = CreateButton(
            outputX,
            outputY + 2 * 5,
            "DEC/10",
            outputWidth,
            outputHeight
        );
        _buttonDecimal.Click += OnDecimalClick;
        Controls.Add(_buttonDecimal);

        _output8Box = CreateTextBox(5, outputY * 2 + 3 * 5, outputWidth, outputHeight);
        _output8Box.Enter += OnInputChanged;
        Controls.Add(_output8Box);

        _buttonOctal = CreateButton(
            outputX,
            outputY * 2 + 3 * 5,
            "OCT/8",
            outputWidth,
            outputHeight
        );
        _buttonOctal.Click += OnOctalClick;
        Controls.Add(_buttonOctal);

        _output2Box = CreateTextBox(5, outputY * 3 + 4 * 5, outputWidth, outputHeight);
        _output2Box.Enter += OnInputChanged;
        Controls.Add(_output2Box);

        _buttonBinary = CreateButton(
            outputX,
            outputY * 3 + 4 * 5,
            "BIN/2",
            outputWidth,
            outputHeight
        );
        _buttonBinary.Click += OnBinaryClick;
        Controls.Add(_buttonBinary);

        _outputCustomBox = CreateTextBox(5, outputY * 4 + 5 * 5, outputWidth, outputHeight);
        _outputCustomBox.Enter += OnInputChanged;
        Controls.Add(_outputCustomBox);

        _customRadixBox = CreateTextBox(
            outputX,
            outputY * 4 + 5 * 5,
            outputWidth / 2 - 5,
            outputHeight
        );
        _customRadixBox.Enter += OnInputChanged;
        Controls.Add(_customRadixBox);

        _buttonCustom = CreateButton(
            outputX + outputWidth / 2,
            outputY * 4 + 5 * 5,
            "<--(2-36)",
            outputWidth / 2,
            outputHeight
        );
        _buttonCustom.Click += OnCustomClick;
        Controls.Add(_buttonCustom);

        _buttonA = CreateButton(row1X, row1Y, "A", x, y);
        _buttonA.Click += (_, _) => Append("A");
        Controls.Add(_buttonA);

        _button1 = CreateButton(row2X, row1Y, "1", x, y);
        _button1.Click += (_, _) => Append("1");
        Controls.Add(_button1);

        _buttonBinaryDigit = CreateButton(row3X, row1Y, "2", x, y);
        _buttonBinaryDigit.Click += (_, _) => Append("2");
        Controls.Add(_buttonBinaryDigit);

        _button3 = CreateButton(row4X, row1Y, "3", x, y);
        _button3.Click += (_, _) => Append("3");
        Controls.Add(_button3);

        _buttonB = CreateButton(row1X, row2Y, "B", x, y);
        _buttonB.Click += (_, _) => Append("B");
        Controls.Add(_buttonB);

        _button4 = CreateButton(row2X, row2Y, "4", x, y);
        _button4.Click += (_, _) => Append("4");
        Controls.Add(_button4);

        _button5 = CreateButton(row3X, row2Y, "5", x, y);
        _button5.Click += (_, _) => Append("5");
        Controls.Add(_button5);

        _button6 = CreateButton(row4X, row2Y, "6", x, y);
        _button6.Click += (_, _) => Append("6");
        Controls.Add(_button6);

        _buttonC = CreateButton(row1X, row3Y, "C", x, y);
        _buttonC.Click += (_, _) => Append("C");
        Controls.Add(_buttonC);

        _button7 = CreateButton(row2X, row3Y, "7", x, y);
        _button7.Click += (_, _) => Append("7");
        Controls.Add(_button7);

        _buttonOctalDigit = CreateButton(row3X, row3Y, "8", x, y);
        _buttonOctalDigit.Click += (_, _) => Append("8");
        Controls.Add(_buttonOctalDigit);

        _button9 = CreateButton(row4X, row3Y, "9", x, y);
        _button9.Click += (_, _) => Append("9");
        Controls.Add(_button9);

        _buttonD = CreateButton(row1X, row4Y, "D", x, y);
        _buttonD.Click += (_, _) => Append("D");
        Controls.Add(_buttonD);

        _buttonE = CreateButton(row2X, row4Y, "E", x, y);
        _buttonE.Click += (_, _) => Append("E");
        Controls.Add(_buttonE);

        _button0 = CreateButton(row3X, row4Y, "0", x, y);
        _button0.Click += (_, _) => Append("0");
        Controls.Add(_button0);

        _buttonF = CreateButton(row4X, row4Y, "F", x, y);
        _buttonF.Click += (_, _) => Append("F");
        Controls.Add(_buttonF);
    }
}
