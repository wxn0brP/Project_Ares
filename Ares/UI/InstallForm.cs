using System.Diagnostics;

namespace Ares;

internal sealed partial class InstallForm : Form
{
    private readonly string _desktopDirectory;
    private int _step;
    private bool _standardInstall = true;
    private string _installDirectory = string.Empty;
    private string _installRoot = string.Empty;

    public static void ShowWindow()
    {
        if (!NetworkService.PingUrl(true))
        {
            return;
        }

        try
        {
            NetworkService.DownloadFile(AppConfig.Url + "Ares/logo.ico", AppPaths.LogoFile);
        }
        catch
        {
            // The installer can still run with the bundled icon.
        }

        FormRunner.RunAndWait(() => new InstallForm());
    }

    public InstallForm()
    {
        _desktopDirectory =
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\";

        InitializeComponent();
        RenderWelcome();
    }

    protected override void OnFormClosing(FormClosingEventArgs args)
    {
        if (File.Exists(AppPaths.LogoFile))
        {
            File.Delete(AppPaths.LogoFile);
        }

        if (File.Exists(AppPaths.LibraryFile))
        {
            File.Delete(AppPaths.LibraryFile);
        }

        base.OnFormClosing(args);
    }

    private void Advance()
    {
        switch (_step)
        {
            case 0:
                RenderLicense();
                _step = 1;
                break;

            case 1:
                RenderProgress();
                _step = 2;
                Install(_standardInstall, _installDirectory);
                break;

            case 2:
                Thread.Sleep(500);
                string launcher = _installRoot + "Ares\\Ares_Launcher.exe";
                if (File.Exists(launcher))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        WorkingDirectory = _installRoot + "Ares\\",
                        FileName = launcher,
                    });
                }

                Close();
                break;
        }
    }

    private void ChooseDirectory()
    {
        RenderLicense();
        _step = 1;

        string directory = Directory.GetCurrentDirectory() + "\\";
        try
        {
            using FolderBrowserDialog dialog = new() { SelectedPath = _desktopDirectory };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                directory = dialog.SelectedPath + "\\";
            }
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(exception.ToString(), "install");
        }

        _standardInstall = false;
        _installDirectory = directory;
    }

    private void Install(bool standard, string directory)
    {
        if (!NetworkService.PingUrl(true))
        {
            return;
        }

        SetProgress(20, "Create Directory");
        _installRoot = standard
            ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\"
            : directory;

        InstallService.EnsureDirectory(_installRoot + "Ares");

        SetProgress(50, "Copy files...");
        string? currentExecutable = Process.GetCurrentProcess().MainModule?.FileName;
        if (!string.IsNullOrEmpty(currentExecutable))
        {
            InstallService.CopyFile(currentExecutable, _installRoot + "Ares/Ares_Launcher.exe");
        }

        Thread.Sleep(1000);
        InstallService.CopyFile(AppPaths.LogoFile, _installRoot + "Ares/logo.ico");

        if (standard)
        {
            SetProgress(85, "Create Icon");
            InstallService.CreateDesktopShortcut(_desktopDirectory, _installRoot);
        }

        string previousDirectory = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(_installRoot + "Ares");
            UpdateService.CheckFiles();
            TrayNotifier.ShowBalloon(
                string.Empty,
                "Project Ares has been successfully installed!",
                iconPath: _installRoot + "Ares\\logo.ico"
            );
        }
        catch
        {
            // Installation completed even if the post-install step failed.
        }
        finally
        {
            Directory.SetCurrentDirectory(previousDirectory);
        }

        File.WriteAllText(_installRoot + "Ares/instaled.txt", standard ? "local" : "move");

        try
        {
            ShellIntegration.RegisterAresExtension();
        }
        catch
        {
            // Registry integration is optional.
        }

        SetProgress(100, "Done!");
        _okButton.Enabled = true;
    }

    private void SetProgress(int percent, string text)
    {
        _progressBar.Value = percent;
        _progressLabel.Text = text;
    }
}
