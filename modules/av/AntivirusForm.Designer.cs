#nullable enable

namespace Ares;

public sealed partial class AntivirusForm : Form
{
    private System.ComponentModel.IContainer? components;
    private MenuStrip _menu = null!;
    private ToolStripMenuItem _fileMenu = null!;
    private ToolStripMenuItem _folderMenu = null!;
    private ToolStripMenuItem _folderItem = null!;
    private ToolStripMenuItem _folderRecursiveItem = null!;
    private ToolStripMenuItem _cancelItem = null!;
    private ToolStripMenuItem _showItem = null!;
    private ProgressBar _progressBar = null!;
    private ListBox _fileList = null!;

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
        ModuleTheme theme = ModuleTheme.Load();

        components = new System.ComponentModel.Container();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(460, 170);
        Text = "Ares - Anty Wirus";
        Icon = new Icon("logo.ico");
        MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;

        BackColor = theme.BackColor;
        ForeColor = theme.FontColor;
        if (theme.UseDarkTitleBar)
        {
            ModuleDarkTitleBar.Set(Handle, true);
        }

        _menu = new MenuStrip
        {
            Location = new Point(0, 0),
            Size = new Size(460, 5),
            BackColor = theme.ElementBackColor,
        };

        _fileMenu = CreateMenuItem("Plik");
        _fileMenu.Click += ScanFile_Click;
        _menu.Items.Add(_fileMenu);

        _folderMenu = new ToolStripMenuItem("Folder")
        {
            ForeColor = theme.ElementFontColor,
            Font = new Font("Consolas", 11),
        };

        _folderItem = CreateMenuItem("Folder");
        _folderItem.Click += ScanFolder_Click;

        _folderRecursiveItem = CreateMenuItem("Folder i Podfoldery");
        _folderRecursiveItem.Click += ScanFolderRecursive_Click;

        _cancelItem = CreateMenuItem("Anuluj");
        _cancelItem.Click += Cancel_Click;

        _folderMenu.DropDownItems.AddRange(
            new ToolStripItem[] { _folderItem, _folderRecursiveItem, _cancelItem }
        );
        _menu.Items.Add(_folderMenu);

        _showItem = CreateMenuItem("Pokaż");
        _showItem.Click += ShowResult_Click;
        _menu.Items.Add(_showItem);

        _progressBar = new ProgressBar
        {
            Location = new Point(5, 30),
            Size = new Size(450, 20),
            Visible = true,
            Minimum = 0,
            Step = 1,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };

        _fileList = new ListBox
        {
            Location = new Point(5, 55),
            Size = new Size(450, 120),
            Font = new Font("Consolas", 11),
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };

        Controls.Add(_menu);
        Controls.Add(_progressBar);
        Controls.Add(_fileList);
    }

    private ToolStripMenuItem CreateMenuItem(string text)
    {
        ModuleTheme theme = ModuleTheme.Load();
        return new ToolStripMenuItem
        {
            Font = new Font("Consolas", 11),
            Text = text,
            BackColor = theme.ElementBackColor,
            ForeColor = theme.ElementFontColor,
        };
    }
}
