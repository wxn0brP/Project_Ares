namespace Ares;

public sealed partial class NumberSystemForm : Form
{
    private ModuleTheme _theme = ModuleTheme.Load();
    private TextBox _activeInput = null!;

    public void Init(string plusParams, string configJson)
    {
        try
        {
            if (string.IsNullOrEmpty(plusParams))
            {
                throw new ArgumentException("uruchom sys");
            }

            string[] args = plusParams.Split("/;/");
            if (args.Length == 0)
            {
                throw new ArgumentException("ilosc arg");
            }

            if (args[0] is "help" or "/?")
            {
                MessageBox.Show("pod(2-36) pod(2-36) liczba");
                return;
            }

            if (args.Length < 3)
            {
                throw new ArgumentException("ilosc arg");
            }

            string[] result = ConvertValue(int.Parse(args[0]), int.Parse(args[1]), args[2]);
            MessageBox.Show(
                "16: "
                    + result[0]
                    + "\n10: "
                    + result[1]
                    + "\n8:   "
                    + result[2]
                    + "\n2:   "
                    + result[3]
                    + "\n"
                    + args[1]
                    + ":  "
                    + result[4]
            );
        }
        catch
        {
            Application.Run(this);
        }
    }

    public NumberSystemForm()
    {
        InitializeComponent();
        _activeInput = _output10Box;
        _output10Box.Select();
        UpdateKeypad(_output10Box);
    }

    public void Convert(int sourceRadix, string value)
    {
        int customRadix = 36;
        try
        {
            customRadix = int.Parse(_customRadixBox.Text);
        }
        catch
        {
            _customRadixBox.Text = customRadix.ToString();
        }

        try
        {
            string[] result = ConvertValue(sourceRadix, customRadix, value);
            _output16Box.Text = result[0];
            _output10Box.Text = result[1];
            _output8Box.Text = result[2];
            _output2Box.Text = result[3];
            _outputCustomBox.Text = result[4];
        }
        catch
        {
            _output16Box.Text = "0";
            _output10Box.Text = "0";
            _output8Box.Text = "0";
            _output2Box.Text = "0";
            _outputCustomBox.Text = "0";
        }
    }

    private static string[] ConvertValue(int sourceRadix, int customRadix, string value)
    {
        long number = string.IsNullOrEmpty(value)
            ? 0
            : NumberBaseConverter.ToDecimal(value, sourceRadix);

        return
        [
            NumberBaseConverter.FromDecimal(number, 16),
            NumberBaseConverter.FromDecimal(number, 10),
            NumberBaseConverter.FromDecimal(number, 8),
            NumberBaseConverter.FromDecimal(number, 2),
            NumberBaseConverter.FromDecimal(number, customRadix),
        ];
    }

    private void OnInputChanged(object? sender, EventArgs args)
    {
        if (sender is TextBox textBox)
        {
            _activeInput = textBox;
            UpdateKeypad(textBox);
        }
    }

    private void UpdateKeypad(TextBox textBox)
    {
        bool lettersEnabled =
            textBox == _output16Box || textBox == _outputCustomBox || textBox == _customRadixBox;
        bool decimalOrHigher =
            textBox == _output16Box
            || textBox == _output10Box
            || textBox == _outputCustomBox
            || textBox == _customRadixBox;
        bool octal = textBox == _output8Box;

        _buttonA.Enabled =
            _buttonB.Enabled =
            _buttonC.Enabled =
            _buttonD.Enabled =
            _buttonE.Enabled =
            _buttonF.Enabled =
            lettersEnabled;

        _buttonBinaryDigit.Enabled =
            _button3.Enabled =
            _button4.Enabled =
            _button5.Enabled =
            _button6.Enabled =
            _button7.Enabled =
            decimalOrHigher || octal;

        _buttonOctalDigit.Enabled = _button9.Enabled = decimalOrHigher;
    }

    private void Append(string value)
    {
        _activeInput.Text += value;
    }

    private void OnHexClick(object? sender, EventArgs args)
    {
        Convert(16, _output16Box.Text);
    }

    private void OnDecimalClick(object? sender, EventArgs args)
    {
        Convert(10, _output10Box.Text);
    }

    private void OnOctalClick(object? sender, EventArgs args)
    {
        Convert(8, _output8Box.Text);
    }

    private void OnBinaryClick(object? sender, EventArgs args)
    {
        Convert(2, _output2Box.Text);
    }

    private void OnCustomClick(object? sender, EventArgs args)
    {
        try
        {
            Convert(int.Parse(_customRadixBox.Text.Trim()), _outputCustomBox.Text);
        }
        catch
        {
            // Ignore an invalid custom radix.
        }
    }
}
