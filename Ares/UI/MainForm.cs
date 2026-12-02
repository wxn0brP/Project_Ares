using System.Diagnostics;

namespace Ares;

internal sealed partial class MainForm : Form
{
    private static bool _resizeEgg;
    private FileSystemWatcher? _watcher;

    public static bool CloseRequested { get; set; }

    public MainForm()
    {
        CloseRequested = false;
        InitializeComponent();
        FormClosing += OnFormClosing;

        BuildMenu();
        InitializeTray();
        BuildCompactLayout();
        RefreshModules();
        StartFileWatcher();
    }

    public void ReloadWindow()
    {
        LanguageService.Initialize();

        ClearControls();
        components?.Dispose();
        components = null;

        InitializeComponent();

        if (WindowState == FormWindowState.Maximized)
        {
            BuildExpandedLayout();
        }
        else
        {
            BuildCompactLayout();
        }

        BuildMenu();
        InitializeTray();
        RefreshModules();
    }

    public void RefreshModules()
    {
        _moduleList?.Items.Clear();
        _moduleDropdown?.DropDownItems.Clear();

        foreach (string module in ModuleService.GetModules())
        {
            if (!module.Contains('-'))
            {
                continue;
            }

            _moduleList?.Items.Add(module);

            ToolStripButton button = new() { Text = module };
            button.Click += ModuleMenuItem_Click;
            _moduleDropdown?.DropDownItems.Add(button);
        }
    }

    private void ClearControls()
    {
        while (Controls.Count > 0)
        {
            Controls[0].Dispose();
        }
    }

    private void StartFileWatcher()
    {
        if (Debugger.IsAttached)
        {
            return;
        }

        try
        {
            _watcher = new FileSystemWatcher("./")
            {
                Filter = AppPaths.RandomFile,
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.Attributes,
            };
            _watcher.Changed += (_, _) => OnTrayClick(this, EventArgs.Empty);
            _watcher.EnableRaisingEvents = true;
        }
        catch
        {
            _watcher?.Dispose();
            _watcher = null;
        }
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs args)
    {
        if (ModifierKeys == Keys.Shift)
        {
            CloseRequested = true;
        }

        if (!CloseRequested)
        {
            args.Cancel = true;
            Hide();
            return;
        }

        _watcher?.Dispose();
        _trayIcon?.Dispose();
        ReputationService.WriteScore();
    }

    private void OnModuleListKeyPress(object? sender, KeyPressEventArgs args)
    {
        if (args.KeyChar == (char)Keys.Return)
        {
            Ok_Click(sender, EventArgs.Empty);
        }
    }

    private void RunBuiltIn(string name)
    {
        switch (name)
        {
            case "info":
                FormRunner.Run(() => new InfoForm());
                break;
        }
    }

    private static void ApplyEventLogo(PictureBox logo)
    {
        try
        {
            string eventName = NetworkService
                .DownloadString(AppConfig.Url + "Ares/evtLogo.txt")
                .Trim();
            if (string.IsNullOrEmpty(eventName))
            {
                logo.ImageLocation = AppPaths.Logo64File;
                return;
            }

            string path = Path.Combine(AppPaths.LogoDirectory, eventName + ".ico");
            if (!File.Exists(path))
            {
                NetworkService.DownloadFile(
                    AppConfig.Url + "Ares/logo/" + eventName + ".ico",
                    path
                );
            }

            logo.ImageLocation = path;
        }
        catch
        {
            logo.ImageLocation = AppPaths.Logo64File;
        }
    }

    private void Info_Click(object? sender, EventArgs args) => RunBuiltIn("info");

    private void Exit_Click(object? sender, EventArgs args)
    {
        CloseRequested = true;
        Close();
    }

    private void RefreshModules_Click(object? sender, EventArgs args)
    {
        RefreshModules();
    }

    private void ChangeLanguage_Click(object? sender, EventArgs args)
    {
        if (File.Exists(AppPaths.CurrentLanguageFile))
        {
            File.WriteAllText(AppPaths.CurrentLanguageFile, string.Empty);
        }

        ReloadWindow();
    }

    private void ModuleMenuItem_Click(object? sender, EventArgs args)
    {
        if (sender is ToolStripButton button)
        {
            ModuleService.StartModule(button.Text ?? string.Empty);
        }
    }

    private void CheckUpdates_Click(object? sender, EventArgs args)
    {
        if (!UpdateService.Update())
        {
            return;
        }

        RefreshModules();
        MessageBox.Show(LanguageService.Get("Wszystko już jest aktualne") + "!");
    }

    private void Ok_Click(object? sender, EventArgs args)
    {
        if (_moduleList is null)
        {
            return;
        }

        string moduleName = _moduleList.GetItemText(_moduleList.SelectedItem) ?? string.Empty;
        if (string.IsNullOrEmpty(moduleName))
        {
            return;
        }

        ModuleService.StartModule(moduleName);
    }

    private void Logout_Click(object? sender, EventArgs args)
    {
        if (!Directory.Exists(AppPaths.DataDirectory))
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
        }

        DialogResult result = MessageBox.Show(
            LanguageService.Get("Czy napewno chcesz się wylogować") + "?",
            string.Empty,
            MessageBoxButtons.YesNo
        );
        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            CredentialStore.DeleteLicense();
        }
        catch
        {
            return;
        }

        result = MessageBox.Show(
            LanguageService.Get("Czy chcesz też usunąć dane logowania") + "?",
            string.Empty,
            MessageBoxButtons.YesNo
        );
        if (result == DialogResult.Yes)
        {
            try
            {
                CredentialStore.DeleteLogin();
            }
            catch
            {
                return;
            }
        }

        CloseRequested = true;
        Close();
        AppBootstrap.Run();
    }

    private void Login_Click(object? sender, EventArgs args)
    {
        ProService.Login();
        ReloadWindow();
    }

    private void Logo_Click(object? sender, EventArgs args)
    {
        if (ModifierKeys != (Keys.Control | Keys.Shift))
        {
            return;
        }

        if (_resizeEgg)
        {
            return;
        }

        _resizeEgg = true;
        Resize += OnResizeStateChanged;
        MaximizeBox = true;
    }

    private void OnTrayClick(object? sender, EventArgs args)
    {
        Show();
        WindowState = FormWindowState.Normal;
    }
}
