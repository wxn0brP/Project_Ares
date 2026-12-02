using Jint;

namespace Ares;

/// <summary>
/// Koder/dekoder textu (moduł kd).
/// </summary>
public sealed partial class KdForm : Form
{
    private Jint.Engine? _engine;
    private ModuleTheme _theme = ModuleTheme.Load();
    private string[] _templateLines = [];
    private bool _hasTemplate;

    private RadioButton _selectedMode = null!;

    public void Init(string plusParams, string configJson)
    {
        Application.Run(this);
    }

    public KdForm()
    {
        LoadTemplate();
        InitializeComponent();
    }

    public void Execute(string code)
    {
        try
        {
            _engine?.Execute(code);
        }
        catch
        {
            // Template code is untrusted and optional.
        }
    }

    private void LoadTemplate()
    {
        string[] result = TemplateSupport.Load("kd", "KD");
        if (result.Length < 2 || result[0] != "false")
        {
            return;
        }

        _templateLines = result[1].Split('\n');
        _engine = TemplateSupport.CreateEngine();
        ModuleTheme? templateTheme = TemplateSupport.ParseConfig(_templateLines[0]);
        if (templateTheme is not null)
        {
            _theme = templateTheme;
        }

        _hasTemplate = _engine is not null;
    }

    private void Convert()
    {
        string content = _contentsBox.Text;
        string mode = _selectedMode.Name.ToLowerInvariant();

        if (File.Exists(content))
        {
            content = File.ReadAllText(content);
        }

        try
        {
            string result = mode == "k" ? KdCipher.Encode(content) : KdCipher.Decode(content);
            _resultBox.Text = result;
        }
        catch (KdCipherException exception)
        {
            _resultBox.Text = exception.Message;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Return)
        {
            Convert();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void OnModeChanged(object? sender, EventArgs args)
    {
        if (sender is RadioButton button && button.Checked)
        {
            _selectedMode = button;
        }
    }

    private void OnConfirmClick(object? sender, EventArgs args)
    {
        Convert();
    }

    private void InitializeTemplate()
    {
        if (!_hasTemplate || _engine is null)
        {
            return;
        }

        _engine.SetValue("kdWyborK", _encodeRadio);
        _engine.SetValue("kdWyborD", _decodeRadio);
        _engine.SetValue("ok", _confirmButton);
        _engine.SetValue("contentsTB", _contentsBox);
        _engine.SetValue("resultTB", _resultBox);
        _engine.SetValue("objT", this);

        for (int i = 1; i < _templateLines.Length; i++)
        {
            Execute(_templateLines[i]);
        }
    }
}
