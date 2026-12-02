namespace Ares;

public sealed partial class AntivirusForm
{
    private void ScanFile_Click(object? sender, EventArgs args)
    {
        try
        {
            using OpenFileDialog dialog = new();
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string result = StatusText(GetScanner().Scan(dialog.FileName));
            MessageBox.Show("Plik: " + result);
        }
        catch (Exception exception)
        {
            MessageBox.Show("Wystąpił błąd!\n\nInformacja deweloperska:\n" + exception);
        }
    }

    private void ShowResult_Click(object? sender, EventArgs args)
    {
        MessageBox.Show(_fileList.GetItemText(_fileList.SelectedItem));
    }

    private void Cancel_Click(object? sender, EventArgs args)
    {
        _continueScan = false;
    }

    private void ScanFolder_Click(object? sender, EventArgs args)
    {
        ScanDirectory(false);
    }

    private void ScanFolderRecursive_Click(object? sender, EventArgs args)
    {
        ScanDirectory(true);
    }

    private async void ScanDirectory(bool includeSubdirectories)
    {
        _continueScan = true;

        try
        {
            using FolderBrowserDialog dialog = new();
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            Text = "Ares - Anty Wirus - Skanowanie";
            string[] files = Directory.GetFiles(
                dialog.SelectedPath,
                "*.*",
                includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly
            );

            if (files.Length > 1_000)
            {
                Text = "Ares - Anty Wirus";
                MessageBox.Show(
                    "Niestety, ale ten antywirus jest jeszcze zbyt słaby, aby przeskanować taką ilość plików! "
                        + "Aktualnie maksymalna ilość plików to 1000."
                );
                return;
            }

            _progressBar.Value = 0;
            _fileList.Items.Clear();
            _fileList.Items.Add("OK - Nie znaleziono zagrożenia, WIRUS - Plik jest zagrożeniem!");
            _fileList.Items.Add(dialog.SelectedPath);

            List<string> threats = [];
            _progressBar.Maximum = files.Length;

            for (int i = 0; i < files.Length; i++)
            {
                if (!_continueScan)
                {
                    break;
                }

                int result = 0;
                await Task.Run(() => result = GetScanner().Scan(files[i]));

                string relativePath = Path.GetRelativePath(dialog.SelectedPath, files[i]);
                if (result != 0 && result != 2)
                {
                    threats.Add(StatusText(result) + " " + relativePath);
                }

                _fileList.Items.Add(StatusText(result, false) + " " + relativePath);
                _progressBar.Value = i;
            }

            _progressBar.Value = _progressBar.Maximum;
            Text = "Ares - Anty Wirus";
            MessageBox.Show(
                "Wykryto "
                    + threats.Count
                    + " wirusów lub zagrożeń!\n"
                    + string.Join("\n", threats)
            );
            _progressBar.Value = 0;
        }
        catch (Exception exception)
        {
            MessageBox.Show("Wystąpił błąd!\n\nInformacja deweloperska:\n" + exception);
        }
    }
}
