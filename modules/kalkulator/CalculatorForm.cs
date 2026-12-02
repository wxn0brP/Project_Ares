using System.Text.RegularExpressions;
using Jint;

namespace Ares;

public sealed partial class CalculatorForm : Form
{
    private Engine? _templateEngine;
    private Engine _calculatorEngine = null!;
    private ModuleTheme _theme = ModuleTheme.Load();
    private string[] _templateLines = [];
    private bool _hasTemplate;

    public void Init(string plusParams, string configJson)
    {
        Application.Run(this);
    }

    public CalculatorForm()
    {
        LoadTemplate();

        _calculatorEngine = new Engine();
        _calculatorEngine.Execute(
            @"
            function sqrt(x, y) { return Math.pow(x, 1 / y); }
            function ctan(x) { return 1 / Math.tan(x); }
            "
        );

        InitializeComponent();
    }

    public void ExecuteTemplate(string code)
    {
        try
        {
            _templateEngine?.Execute(code);
        }
        catch
        {
            // Template code is optional.
        }
    }

    private void LoadTemplate()
    {
        string[] result = TemplateSupport.Load("kalkulator", "kalkulator");
        if (result.Length < 2 || result[0] != "false")
        {
            return;
        }

        _templateLines = result[1].Split('\n');
        _templateEngine = TemplateSupport.CreateEngine();
        ModuleTheme? templateTheme = TemplateSupport.ParseConfig(_templateLines[0]);
        if (templateTheme is not null)
        {
            _theme = templateTheme;
        }

        _hasTemplate = _templateEngine is not null;
    }

    private void Evaluate()
    {
        try
        {
            _resultBox.Text = _calculatorEngine
                .Evaluate(BuildExpression(_resultBox.Text))
                .ToString();
        }
        catch
        {
            // Invalid expressions keep the previous value.
        }
    }

    private void Clear()
    {
        _resultBox.Text = string.Empty;
    }

    private void Backspace()
    {
        if (_resultBox.Text.Length > 0)
        {
            _resultBox.Text = _resultBox.Text.Remove(_resultBox.Text.Length - 1);
        }
    }

    private void Append(string value)
    {
        _resultBox.Text += value;
    }

    private static string BuildExpression(string input)
    {
        string withPi = input.Replace("π", "Math.PI", StringComparison.Ordinal);
        return Regex.Replace(
            withPi,
            @"\b(pow|sqrt|sin|cos|tan|ctan)\b",
            match =>
                match.Value switch
                {
                    "pow" => "Math.pow",
                    "sin" => "Math.sin",
                    "cos" => "Math.cos",
                    "tan" => "Math.tan",
                    _ => match.Value,
                }
        );
    }
}
