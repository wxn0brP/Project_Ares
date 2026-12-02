using Jint;

namespace Ares;

internal static class ScriptEngine
{
    private static Engine? _engine;

    public static Engine Engine => _engine ??= Create();

    public static void Initialize()
    {
        _ = Engine;
    }

    public static void Execute(string code)
    {
        Engine.Execute(code);
    }

    public static void ExecuteFile(string path)
    {
        if (!File.Exists(path))
        {
            ErrorReporter.Report("Plik nie istnieje: " + path, "js");
            return;
        }

        Engine.Execute(File.ReadAllText(path));
    }

    private static Engine Create()
    {
        Engine engine = new();
        engine.SetValue("msg", new Action<string>(message => MessageBox.Show(message)));
        engine.SetValue("network", new ScriptNetwork());
        engine.SetValue("modules", new ScriptModules());
        engine.SetValue("language", new ScriptLanguage());
        engine.SetValue("config", new ScriptConfig());
        return engine;
    }
}
