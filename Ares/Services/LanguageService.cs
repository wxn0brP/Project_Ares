using System.Text.Json;

namespace Ares;

internal static class LanguageService
{
    private static string[][]? _words;

    public static string CurrentLanguage { get; private set; } = "pl";

    public static void Initialize()
    {
        _words = null;
        CurrentLanguage = string.Empty;

        string[] files = Directory.Exists(AppPaths.LanguagesDirectory)
            ? Directory.GetFiles(AppPaths.LanguagesDirectory, "*.json")
            : [];

        string[] options = new string[files.Length + 1];
        options[0] = "pl";
        for (int i = 0; i < files.Length; i++)
        {
            files[i] = Path.GetFileNameWithoutExtension(files[i]);
            options[i + 1] = ModuleService.GetName(files[i]);
        }

        bool needsSelection = false;
        if (File.Exists(AppPaths.CurrentLanguageFile))
        {
            CurrentLanguage = File.ReadAllText(AppPaths.CurrentLanguageFile).Trim();
            bool found = options.Contains(CurrentLanguage, StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(CurrentLanguage) || !found)
            {
                needsSelection = true;
            }
        }
        else
        {
            needsSelection = true;
        }

        if (needsSelection)
        {
            using LanguageSelectionForm form = new(options);
            CurrentLanguage = form.ShowDialog() == DialogResult.OK
                ? form.SelectedLanguage
                : "pl";
            File.WriteAllText(AppPaths.CurrentLanguageFile, CurrentLanguage);
        }

        if (CurrentLanguage == "pl")
        {
            return;
        }

        int index = Array.FindIndex(
            files,
            file => file.StartsWith(CurrentLanguage, StringComparison.OrdinalIgnoreCase)
        );
        if (index < 0 || index >= files.Length)
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(
                Path.Combine(AppPaths.LanguagesDirectory, files[index] + ".json")
            );
            string[][]? words = JsonSerializer.Deserialize<string[][]>(json);
            _words = words;
        }
        catch
        {
            _words = null;
        }
    }

    public static string Get(string word)
    {
        if (_words is null || CurrentLanguage == "pl")
        {
            return word;
        }

        foreach (string[] pair in _words)
        {
            if (pair.Length >= 2 && pair[0] == word)
            {
                return pair[1];
            }
        }

        return word;
    }
}
