namespace Ares;

internal sealed class LoginForm : Form
{
    private Button _confirmButton = null!;
    private TextBox _loginBox = null!;
    private TextBox _passwordBox = null!;
    private Label _loginLabel = null!;
    private Label _passwordLabel = null!;

    public bool Verified { get; private set; }

    public LoginForm()
    {
        InitializeComponent();

        (string login, string password) = CredentialStore.ReadLogin();
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            return;
        }

        _loginBox.Text = login;
        _passwordBox.Text = password;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Return)
        {
            Submit();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Submit()
    {
        try
        {
            string login = _loginBox.Text;
            string password = _passwordBox.Text;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                return;
            }

            LicenseCheckResult result = LicenseService.Verify(login, password);
            if (!result.Success)
            {
                _loginLabel.Text =
                    LanguageService.Get("Login")
                    + ": - "
                    + LanguageService.Get("Nieudane logowanie")
                    + "!";
                return;
            }

            CredentialStore.WriteLogin(login, password);

            if (!result.HasLicense)
            {
                _loginLabel.Text =
                    LanguageService.Get("Login")
                    + ": - "
                    + LanguageService.Get("Brak licencji")
                    + "!";
                return;
            }

            _loginLabel.Text = LanguageService.Get("Login") + ": - OK";
            CredentialStore.WriteLicenseExpiry(result.Expiry);
            Verified = true;
            Close();
        }
        catch (Exception exception)
        {
            ErrorReporter.Report("Błąd logowania " + exception, "login");
        }
    }

    private void InitializeComponent()
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 200);
        Text = "Ares - " + LanguageService.Get("logowanie");
        Icon = new Icon(AppPaths.LogoFile);
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        theme.Apply(this);

        _loginLabel = new Label
        {
            Location = new Point(5, 6),
            Size = new Size(295, 30),
            Font = new Font("Consolas", 11),
            Text = LanguageService.Get("Login") + ":",
            ForeColor = theme.ElementFontColor,
        };

        _loginBox = new TextBox
        {
            Location = new Point(5, 40),
            Size = new Size(390, 30),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };

        _passwordLabel = new Label
        {
            Location = new Point(5, 85),
            Size = new Size(295, 30),
            Font = new Font("Consolas", 11),
            Text = LanguageService.Get("Hasło") + ":",
            ForeColor = theme.ElementFontColor,
        };

        _passwordBox = new TextBox
        {
            Location = new Point(5, 120),
            Size = new Size(390, 30),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            UseSystemPasswordChar = true,
        };

        _confirmButton = new Button
        {
            Location = new Point(5, 160),
            Size = new Size(390, 30),
            Font = new Font("Consolas", 11),
            Text = LanguageService.Get("Zaloguj"),
            UseVisualStyleBackColor = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        _confirmButton.Click += (_, _) => Submit();

        Controls.Add(_loginLabel);
        Controls.Add(_loginBox);
        Controls.Add(_passwordLabel);
        Controls.Add(_passwordBox);
        Controls.Add(_confirmButton);

        ResumeLayout(false);
    }
}
