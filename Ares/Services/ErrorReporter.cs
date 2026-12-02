namespace Ares;

internal static class ErrorReporter
{
    public static void Report(string error, string source = "Lib", string? displayText = null)
    {
        FatalErrorLogger.Log(new InvalidOperationException($"[{source}] {error}"));

        string text = string.IsNullOrWhiteSpace(displayText)
            ? LanguageService.Get("Wystąpił problem") + "!"
            : displayText;

        FormRunner.Run(() => new ErrorDialog(source, text) { ErrorDetails = error });
    }
}
