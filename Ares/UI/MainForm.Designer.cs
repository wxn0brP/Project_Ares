#nullable enable

namespace Ares;

internal sealed partial class MainForm
{
    private System.ComponentModel.IContainer? components;
    private MenuStrip? _menu;
    private ToolStripMenuItem? _actionsMenu;
    private ToolStripMenuItem? _refreshMenu;
    private PictureBox? _logo;
    private Button? _okButton;
    private ListBox? _moduleList;
    private WebBrowser? _browser;
    private FormWindowState? _lastWindowState;
    private int _maximizedWidth;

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
        _maximizedWidth = Screen.FromControl(this).Bounds.Width;
        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(320, 160);
        Text = "Ares - " + LanguageService.CurrentLanguage;
        Icon = new Icon(AppPaths.LogoFile);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Theme.Current.Apply(this);
    }

    private void BuildMenu()
    {
        Theme theme = Theme.Current;
        int width = WindowState == FormWindowState.Maximized
            ? _maximizedWidth
            : ClientSize.Width;

        _menu = new MenuStrip
        {
            Location = new Point(0, 0),
            Size = new Size(width, 5),
            BackColor = theme.ElementBackColor,
        };
        Controls.Add(_menu);

        _actionsMenu = new ToolStripMenuItem(LanguageService.Get("Inne"))
        {
            ForeColor = theme.ElementFontColor,
            Font = new Font("Consolas", 10),
        };
        _actionsMenu.DropDownItems.AddRange(
            new ToolStripItem[]
            {
                CreateMenuItem(LanguageService.Get("Info"), Info_Click),
                CreateMenuItem(LanguageService.Get("Wyjście"), Exit_Click),
                CreateAccountMenuItem(),
                CreateMenuItem("Change lang", ChangeLanguage_Click),
            }
        );
        _menu.Items.Add(_actionsMenu);

        _refreshMenu = new ToolStripMenuItem(LanguageService.Get("Odśwież"))
        {
            ForeColor = theme.ElementFontColor,
            Font = new Font("Consolas", 10),
        };
        _refreshMenu.DropDownItems.AddRange(
            new ToolStripItem[]
            {
                CreateMenuItem(LanguageService.Get("Listę modułów"), RefreshModules_Click),
                CreateMenuItem(LanguageService.Get("Aktualizacje"), CheckUpdates_Click),
            }
        );
        _menu.Items.Add(_refreshMenu);
    }

    private void BuildCompactLayout()
    {
        Theme theme = Theme.Current;

        _logo = new PictureBox
        {
            Name = "logo",
            Location = new Point(10, 30),
            Size = new Size(65, 65),
        };
        ApplyEventLogo(_logo);
        _logo.Click += Logo_Click;

        _okButton = new Button
        {
            Name = "okB",
            Location = new Point(10, 95),
            Size = new Size(64, 60),
            Font = new Font("Consolas", 11),
            Text = "OK",
            UseVisualStyleBackColor = true,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
        };
        _okButton.Click += Ok_Click;

        _moduleList = new ListBox
        {
            Location = new Point(80, 35),
            Size = new Size(235, 130),
            Font = new Font("Consolas", 10),
            Name = "modules",
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
            ScrollAlwaysVisible = false,
            BorderStyle = BorderStyle.FixedSingle,
        };
        _moduleList.KeyPress += OnModuleListKeyPress;

        Controls.Add(_logo);
        Controls.Add(_okButton);
        Controls.Add(_moduleList);
    }

    private void BuildExpandedLayout()
    {
        _browser = new WebBrowser
        {
            Dock = DockStyle.Fill,
        };
        Controls.Add(_browser);
        _browser.Navigate("http://localhost:14882/ainw/");
    }

    private void OnResizeStateChanged(object? sender, EventArgs args)
    {
        if (WindowState == _lastWindowState)
        {
            return;
        }

        _lastWindowState = WindowState;

        if (WindowState == FormWindowState.Maximized)
        {
            ClearControls();
            BuildExpandedLayout();
            BuildMenu();
        }
        else if (WindowState == FormWindowState.Normal)
        {
            ClearControls();
            BuildCompactLayout();
            BuildMenu();
            RefreshModules();
        }
    }

    private ToolStripMenuItem CreateMenuItem(string text, EventHandler handler)
    {
        Theme theme = Theme.Current;
        ToolStripMenuItem item = new()
        {
            Font = new Font("Consolas", 10),
            Text = text,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };
        item.Click += handler;
        return item;
    }

    private ToolStripMenuItem CreateAccountMenuItem()
    {
        return ProService.IsLoggedIn
            ? CreateMenuItem(LanguageService.Get("Wyloguj się"), Logout_Click)
            : CreateMenuItem(LanguageService.Get("Zaloguj"), Login_Click);
    }
}
