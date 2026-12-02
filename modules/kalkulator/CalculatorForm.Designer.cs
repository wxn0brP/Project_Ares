#nullable enable

using System.Drawing;

namespace Ares;

public sealed partial class CalculatorForm : Form
{
    private const int KeyboardHeight = 200;

    private System.ComponentModel.IContainer? components;
    private TextBox _resultBox = null!;

    private Button _buttonClear = null!;
    private Button _buttonBack = null!;
    private Button _buttonOpen = null!;
    private Button _buttonClose = null!;
    private Button _button1 = null!;
    private Button _button2 = null!;
    private Button _button3 = null!;
    private Button _button4 = null!;
    private Button _button5 = null!;
    private Button _button6 = null!;
    private Button _button7 = null!;
    private Button _button8 = null!;
    private Button _button9 = null!;
    private Button _button0 = null!;
    private Button _buttonPlus = null!;
    private Button _buttonMinus = null!;
    private Button _buttonMultiply = null!;
    private Button _buttonDivide = null!;
    private Button _buttonEquals = null!;
    private Button _buttonDot = null!;
    private Button _buttonPower = null!;
    private Button _buttonSqrt = null!;
    private Button _buttonComma = null!;
    private Button _buttonPi = null!;
    private Button _buttonSin = null!;
    private Button _buttonCos = null!;
    private Button _buttonTan = null!;
    private Button _buttonCtan = null!;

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
        return new Button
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
    }

    private void InitializeComponent()
    {
        const int x = 100;
        const int y = 60;
        const int keyboardHeight = KeyboardHeight;
        const int row1Y = keyboardHeight;
        const int row1X = 5;
        const int row2Y = keyboardHeight + y + 5;
        const int row2X = 5 + x + 5;
        const int row3Y = keyboardHeight + 2 * y + 2 * 5;
        const int row3X = 5 + 2 * x + 2 * 5;
        const int row4Y = keyboardHeight + 3 * y + 3 * 5;
        const int row4X = 5 + 3 * x + 3 * 5;
        const int row5Y = keyboardHeight + 4 * y + 4 * 5;
        const int row6Y = keyboardHeight + 5 * y + 5 * 5;
        const int row7Y = keyboardHeight + 6 * y + 6 * 5;

        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(5 + 4 * x + 4 * 5, row7Y + y + 5);
        Text = "Ares - Kalkulator";
        Icon = new Icon("logo.ico");
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        BackColor = _theme.BackColor;
        ForeColor = _theme.FontColor;
        if (_theme.UseDarkTitleBar)
        {
            ModuleDarkTitleBar.Set(Handle, true);
        }

        _resultBox = new TextBox
        {
            Location = new Point(5, 5),
            Size = new Size(4 * x + 15, keyboardHeight - 10),
            Font = new Font("Consolas", 17),
            AutoSize = false,
            Multiline = true,
            BackColor = _theme.ElementBackColor,
            ForeColor = _theme.ElementFontColor,
        };
        Controls.Add(_resultBox);

        _buttonClear = CreateButton(row1X, row1Y, "C", x, y);
        _buttonClear.Click += (_, _) => Clear();
        Controls.Add(_buttonClear);

        _buttonBack = CreateButton(row2X, row1Y, "<-", x, y);
        _buttonBack.Click += (_, _) => Backspace();
        Controls.Add(_buttonBack);

        _buttonOpen = CreateButton(row3X, row1Y, "(", x, y);
        _buttonOpen.Click += (_, _) => Append("(");
        Controls.Add(_buttonOpen);

        _buttonClose = CreateButton(row4X, row1Y, ")", x, y);
        _buttonClose.Click += (_, _) => Append(")");
        Controls.Add(_buttonClose);

        _button1 = CreateButton(row1X, row2Y, "1", x, y);
        _button1.Click += (_, _) => Append("1");
        Controls.Add(_button1);

        _button2 = CreateButton(row2X, row2Y, "2", x, y);
        _button2.Click += (_, _) => Append("2");
        Controls.Add(_button2);

        _button3 = CreateButton(row3X, row2Y, "3", x, y);
        _button3.Click += (_, _) => Append("3");
        Controls.Add(_button3);

        _buttonPlus = CreateButton(row4X, row2Y, "+", x, y);
        _buttonPlus.Click += (_, _) => Append("+");
        Controls.Add(_buttonPlus);

        _button4 = CreateButton(row1X, row3Y, "4", x, y);
        _button4.Click += (_, _) => Append("4");
        Controls.Add(_button4);

        _button5 = CreateButton(row2X, row3Y, "5", x, y);
        _button5.Click += (_, _) => Append("5");
        Controls.Add(_button5);

        _button6 = CreateButton(row3X, row3Y, "6", x, y);
        _button6.Click += (_, _) => Append("6");
        Controls.Add(_button6);

        _buttonMinus = CreateButton(row4X, row3Y, "-", x, y);
        _buttonMinus.Click += (_, _) => Append("-");
        Controls.Add(_buttonMinus);

        _button7 = CreateButton(row1X, row4Y, "7", x, y);
        _button7.Click += (_, _) => Append("7");
        Controls.Add(_button7);

        _button8 = CreateButton(row2X, row4Y, "8", x, y);
        _button8.Click += (_, _) => Append("8");
        Controls.Add(_button8);

        _button9 = CreateButton(row3X, row4Y, "9", x, y);
        _button9.Click += (_, _) => Append("9");
        Controls.Add(_button9);

        _buttonMultiply = CreateButton(row4X, row4Y, "*", x, y);
        _buttonMultiply.Click += (_, _) => Append("*");
        Controls.Add(_buttonMultiply);

        _buttonEquals = CreateButton(row1X, row5Y, "=", x, y);
        _buttonEquals.Click += (_, _) => Evaluate();
        Controls.Add(_buttonEquals);

        _button0 = CreateButton(row2X, row5Y, "0", x, y);
        _button0.Click += (_, _) => Append("0");
        Controls.Add(_button0);

        _buttonDot = CreateButton(row3X, row5Y, ".", x, y);
        _buttonDot.Click += (_, _) => Append(".");
        Controls.Add(_buttonDot);

        _buttonDivide = CreateButton(row4X, row5Y, "/", x, y);
        _buttonDivide.Click += (_, _) => Append("/");
        Controls.Add(_buttonDivide);

        _buttonPower = CreateButton(row1X, row6Y, "potęga\n(x, y)", x, y);
        _buttonPower.Click += (_, _) => Append("pow(");
        Controls.Add(_buttonPower);

        _buttonSqrt = CreateButton(row2X, row6Y, "√(x, y)", x, y);
        _buttonSqrt.Click += (_, _) => Append("sqrt(");
        Controls.Add(_buttonSqrt);

        _buttonComma = CreateButton(row3X, row6Y, ",", x, y);
        _buttonComma.Click += (_, _) => Append(", ");
        Controls.Add(_buttonComma);

        _buttonPi = CreateButton(row4X, row6Y, "π", x, y);
        _buttonPi.Click += (_, _) => Append("π");
        Controls.Add(_buttonPi);

        _buttonSin = CreateButton(row1X, row7Y, "sin\n(x)", x, y);
        _buttonSin.Click += (_, _) => Append("sin(");
        Controls.Add(_buttonSin);

        _buttonCos = CreateButton(row2X, row7Y, "cos\n(x)", x, y);
        _buttonCos.Click += (_, _) => Append("cos(");
        Controls.Add(_buttonCos);

        _buttonTan = CreateButton(row3X, row7Y, "tan\n(x)", x, y);
        _buttonTan.Click += (_, _) => Append("tan(");
        Controls.Add(_buttonTan);

        _buttonCtan = CreateButton(row4X, row7Y, "ctan\n(x)", x, y);
        _buttonCtan.Click += (_, _) => Append("ctan(");
        Controls.Add(_buttonCtan);

        InitializeTemplate();
    }

    private void InitializeTemplate()
    {
        if (!_hasTemplate || _templateEngine is null)
        {
            return;
        }

        _templateEngine.SetValue(
            "tapeta",
            new Func<string, int>(url =>
            {
                using HttpClient client = new();
                byte[] data = client.GetByteArrayAsync(url).GetAwaiter().GetResult();
                using MemoryStream stream = new(data);
                using Image image = Image.FromStream(stream);

                if (image.Width < ClientSize.Width || image.Height < ClientSize.Height)
                {
                    Bitmap canvas = new(
                        Math.Max(image.Width, ClientSize.Width),
                        Math.Max(image.Height, ClientSize.Height)
                    );
                    using Graphics graphics = Graphics.FromImage(canvas);
                    graphics.Clear(BackColor);
                    graphics.DrawImage(
                        image,
                        (ClientSize.Width - image.Width) / 2,
                        KeyboardHeight + 5,
                        image.Width,
                        image.Height
                    );
                    BackgroundImage = canvas;
                }
                else
                {
                    BackgroundImage = new Bitmap(image);
                }

                foreach (Control control in Controls)
                {
                    if (control is Button button)
                    {
                        button.BackColor = Color.FromArgb(
                            128,
                            button.BackColor.R,
                            button.BackColor.G,
                            button.BackColor.B
                        );
                    }
                }

                return 0;
            })
        );

        _templateEngine.SetValue("objT", this);
        for (int i = 1; i < _templateLines.Length; i++)
        {
            ExecuteTemplate(_templateLines[i]);
        }
    }
}
