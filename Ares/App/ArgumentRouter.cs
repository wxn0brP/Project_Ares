using System.Diagnostics;

namespace Ares;

internal sealed record CommandInfo(string[] Aliases, Action<string[]> Action, string Description);

internal static class ArgumentRouter
{
    public static bool Handle(string[] args)
    {
        if (args.Length == 0)
        {
            return true;
        }

        string first = args[0];
        CommandInfo? command = CreateCommands()
            .FirstOrDefault(item => item.Aliases.Contains(first, StringComparer.Ordinal));

        if (command is null)
        {
            return true;
        }

        command.Action(args);
        return false;
    }

    public static IReadOnlyList<CommandInfo> Commands => CreateCommands();

    private static List<CommandInfo> CreateCommands()
    {
        return
        [
            new CommandInfo(["exit", "-exit"], _ => { }, "Exit."),
            new CommandInfo(
                ["-update"],
                _ => UpdateService.Update(false),
                "Update Ares (not window)"
            ),
            new CommandInfo(
                ["-v"],
                _ => MessageBox.Show("Version: " + AppConfig.Version),
                "Display version"
            ),
            new CommandInfo(
                ["-su"],
                _ => UpdateService.CheckInstallAndUpdate(),
                "Check install and update Ares"
            ),
            new CommandInfo(
                ["-installForm"],
                _ => InstallForm.ShowWindow(),
                "Display install Form window."
            ),
            new CommandInfo(
                ["-inAres"],
                _ =>
                {
                    if (MemoryGuard.CheckAndExitIfOverLimit())
                    {
                        return;
                    }

                    FormRunner.RunAndWait(() => new ScriptConsoleForm());
                },
                "Display inAres window."
            ),
            new CommandInfo(
                ["-u"],
                StartModuleFromPath,
                "Run dll in ares format (params: path, optional: plus params)"
            ),
            new CommandInfo(
                ["-n"],
                StartModuleByName,
                "Run module by name (params: name, optional: plus params)."
            ),
            new CommandInfo(
                ["-add_.ares_to_reg"],
                RegisterFileAssociation,
                "Add .ares extension to registry."
            ),
            new CommandInfo(
                ["-h", "help", "-help", "--help", "/?"],
                _ => FormRunner.RunAndWait(() => new HelpForm(Commands)),
                "Display help."
            ),
        ];
    }

    private static void StartModuleFromPath(string[] args)
    {
        if (args.Length < 2)
        {
            return;
        }

        string plusParams = args.Length > 2
            ? string.Join("/;/", args.Skip(2))
            : string.Empty;
        ModuleService.LoadModule(args[1], null, plusParams);
    }

    private static void StartModuleByName(string[] args)
    {
        if (args.Length < 2)
        {
            return;
        }

        string requested = args[1];
        string[] modules = ModuleService.GetModules();
        string? match = modules.FirstOrDefault(
            module => ModuleService.GetName(module) == requested
        );
        match ??= modules.FirstOrDefault(
            module => ModuleService
                .GetName(module)
                .StartsWith(requested, StringComparison.OrdinalIgnoreCase)
        );
        match ??= modules.FirstOrDefault(
            module => module.Contains(requested, StringComparison.OrdinalIgnoreCase)
        );

        if (match is null)
        {
            ErrorReporter.Report(":err", "module Start");
            return;
        }

        string plusParams = args.Length > 2
            ? string.Join("/;/", args.Skip(2))
            : string.Empty;
        ModuleService.StartModule(match, plusParams);
    }

    private static void RegisterFileAssociation(string[] _)
    {
        UpdateService.CheckInstallAndUpdate();
        ProService.Initialize();

        if (!ProService.IsLoggedIn)
        {
            MessageBox.Show("Aby dodać rozszerzenie wymagana jest wersja Pro.");
            return;
        }

        ShellIntegration.RegisterAresExtension();

        DialogResult result = MessageBox.Show(
            "Czy uruchomić ponownie teraz?",
            "Teraz??",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result == DialogResult.Yes)
        {
            Process.Start("powershell", "shutdown /r");
        }
    }
}
