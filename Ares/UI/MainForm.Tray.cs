namespace Ares;

internal sealed partial class MainForm
{
    private NotifyIcon? _trayIcon;
    private ContextMenuStrip? _contextMenu;
    private ToolStripDropDownButton? _moduleDropdown;

    private void InitializeTray()
    {
        _trayIcon?.Dispose();

        _trayIcon = new NotifyIcon(components!)
        {
            Icon = new Icon(AppPaths.LogoFile),
            Visible = true,
            Text = "Ares",
        };

        _contextMenu = new ContextMenuStrip();
        _trayIcon.ContextMenuStrip = _contextMenu;

        ToolStripButton openButton = new() { Text = LanguageService.Get("Otwórz") };
        openButton.Click += OnTrayClick;
        _contextMenu.Items.Add(openButton);

        _moduleDropdown = new ToolStripDropDownButton(LanguageService.Get("Moduły"));
        _contextMenu.Items.Add(_moduleDropdown);

        ToolStripButton modulesButton = new()
        {
            Text = LanguageService.Get("Listę modułów"),
        };
        modulesButton.Click += RefreshModules_Click;

        ToolStripButton updatesButton = new()
        {
            Text = LanguageService.Get("Aktualizacje"),
        };
        updatesButton.Click += CheckUpdates_Click;

        ToolStripDropDownButton refreshDropdown = new(
            LanguageService.Get("Odśwież"),
            null,
            modulesButton,
            updatesButton
        );
        _contextMenu.Items.Add(refreshDropdown);

        ToolStripButton infoButton = new() { Text = LanguageService.Get("Info") };
        infoButton.Click += Info_Click;
        _contextMenu.Items.Add(infoButton);

        ToolStripButton exitButton = new() { Text = LanguageService.Get("Wyjście") };
        exitButton.Click += Exit_Click;
        _contextMenu.Items.Add(exitButton);

        RefreshModules();
    }
}
