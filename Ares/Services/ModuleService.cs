using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

namespace Ares;

internal static class ModuleService
{
    private static readonly HashSet<string> ResolutionDirectories = new(
        StringComparer.OrdinalIgnoreCase
    );
    private static bool _resolverRegistered;
    public static string[] GetModules() => GetFileNames(AppPaths.ModulesDirectory, ".ares");

    public static string[] GetTemplates() => GetFileNames(AppPaths.TemplatesDirectory, ".js");

    public static string[] GetLanguages() => GetFileNames(AppPaths.LanguagesDirectory, ".json");

    public static string[] GetFileNames(string directory, string extension)
    {
        if (!Directory.Exists(directory))
        {
            return [];
        }

        return Directory
            .GetFiles(directory, "*" + extension)
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrEmpty(name))
            .Select(name => name!)
            .ToArray();
    }

    public static string GetName(string fileName)
    {
        int index = fileName.IndexOf('-');
        return index < 0 ? fileName : fileName[..index];
    }

    public static string GetVersion(string fileName)
    {
        int index = fileName.IndexOf('-');
        return index < 0 ? ":err" : fileName[(index + 1)..];
    }

    public static void StartModule(string moduleName, string plusParams = "")
    {
        FormRunner.Run(() => LoadModule(AppPaths.ModuleFile(moduleName), null, plusParams));
    }

    public static void LoadModule(string path, string? typeName = null, string plusParams = "")
    {
        if (!File.Exists(path))
        {
            ErrorReporter.Report(
                "Plik nie istnieje " + path,
                "Ładowanie modułu f",
                LanguageService.Get("Wystąpił problem z załadowaniem \nmodułu")
            );
            return;
        }

        try
        {
            string moduleDirectory = Path.GetDirectoryName(Path.GetFullPath(path))!;
            EnsureAssemblyResolver(moduleDirectory);

            byte[] data = File.ReadAllBytes(path);
            Assembly assembly = Assembly.Load(data);
            Type? moduleType = typeName is null
                ? FindModuleType(assembly)
                : assembly.GetType(typeName);

            if (moduleType is null)
            {
                throw new InvalidOperationException("Module type was not found.");
            }

            object instance = Activator.CreateInstance(moduleType)
                ?? throw new InvalidOperationException("Module could not be created.");

            MethodInfo method = moduleType.GetMethod(
                "Init",
                BindingFlags.Public | BindingFlags.Instance
            ) ?? throw new InvalidOperationException("Module Init method was not found.");

            object?[] arguments = method.GetParameters().Length switch
            {
                1 => [plusParams],
                2 => [plusParams, ModuleConfigProvider.Get()],
                _ => throw new InvalidOperationException("Unsupported Init signature."),
            };

            method.Invoke(instance, arguments);
        }
        catch (Exception exception)
        {
            ErrorReporter.Report(
                "Load error: path = " + path + " :: \n\n" + exception,
                "Ładowanie modułu e",
                LanguageService.Get("Wystąpił problem z załadowaniem \nmodułu")
            );
        }
    }

    public static void UpdateModules()
    {
        (string[] installed, string[] remote) = GetServerItems(
            "Modules/modules.json",
            "modules",
            GetModules()
        );

        foreach (string local in installed)
        {
            foreach (string server in remote)
            {
                if (!GetName(local).StartsWith(GetName(server), StringComparison.Ordinal))
                {
                    continue;
                }

                if (!IsNewer(server, local))
                {
                    continue;
                }

                File.Delete(AppPaths.ModuleFile(local));
                NetworkService.DownloadFile(
                    AppConfig.Url + "Modules/" + GetName(server) + ".dll",
                    AppPaths.ModuleFile(server)
                );
            }
        }
    }

    public static void UpdateTemplates()
    {
        (string[] installed, string[] remote) = GetServerItems(
            "szablony/szablony.json",
            "szablony",
            GetTemplates()
        );

        foreach (string local in installed)
        {
            foreach (string server in remote)
            {
                if (!GetName(local).StartsWith(GetName(server), StringComparison.Ordinal))
                {
                    continue;
                }

                if (!IsNewer(server, local))
                {
                    continue;
                }

                File.Delete(AppPaths.TemplateFile(local));
                NetworkService.DownloadFile(
                    AppConfig.Url + "szablony/" + GetName(server) + ".js",
                    AppPaths.TemplateFile(server)
                );
            }
        }
    }

    public static void UpdateLanguages()
    {
        (string[] installed, string[] remote) = GetServerItems(
            "lang/lang.json",
            "lang",
            GetLanguages()
        );

        foreach (string local in installed)
        {
            foreach (string server in remote)
            {
                if (!GetName(local).StartsWith(GetName(server), StringComparison.Ordinal))
                {
                    continue;
                }

                if (!IsNewer(server, local))
                {
                    continue;
                }

                File.Delete(AppPaths.LanguageFile(local));
                NetworkService.DownloadFile(
                    AppConfig.Url + "lang/" + GetName(server) + ".json",
                    AppPaths.LanguageFile(server)
                );
            }
        }
    }

    public static void InstallAddons()
    {
        (_, string[] modules) = GetServerItems(
            "Modules/modules.json",
            "modules",
            GetModules()
        );
        foreach (string module in modules)
        {
            TryDownload(
                AppConfig.Url + "Modules/" + GetName(module) + ".dll",
                AppPaths.ModuleFile(module)
            );
        }

        (_, string[] templates) = GetServerItems(
            "szablony/szablony.json",
            "szablony",
            GetTemplates()
        );
        foreach (string template in templates)
        {
            TryDownload(
                AppConfig.Url + "szablony/" + GetName(template) + ".js",
                AppPaths.TemplateFile(template)
            );
        }

        (_, string[] languages) = GetServerItems(
            "lang/lang.json",
            "lang",
            GetLanguages()
        );
        foreach (string language in languages)
        {
            TryDownload(
                AppConfig.Url + "lang/" + GetName(language) + ".json",
                AppPaths.LanguageFile(language)
            );
        }
    }

    private static void EnsureAssemblyResolver(string moduleDirectory)
    {
        ResolutionDirectories.Add(AppContext.BaseDirectory);
        ResolutionDirectories.Add(moduleDirectory);

        if (_resolverRegistered)
        {
            return;
        }

        _resolverRegistered = true;
        AssemblyLoadContext.Default.Resolving += (context, assemblyName) =>
        {
            string fileName = assemblyName.Name + ".dll";
            foreach (string directory in ResolutionDirectories)
            {
                string candidate = Path.Combine(directory, fileName);
                if (File.Exists(candidate))
                {
                    return context.LoadFromAssemblyPath(candidate);
                }
            }

            return null;
        };
    }

    private static Type? FindModuleType(Assembly assembly)    {
        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            types = exception.Types.Where(type => type is not null).Select(type => type!).ToArray();
        }

        return types
            .Where(type => !type.IsAbstract && !type.IsInterface)
            .Where(type => type.GetMethod("Init", BindingFlags.Public | BindingFlags.Instance) is not null)
            .OrderByDescending(type => typeof(Form).IsAssignableFrom(type))
            .ThenByDescending(type => type.GetConstructor(Type.EmptyTypes) is not null)
            .FirstOrDefault();
    }

    private static bool IsNewer(string remote, string local)
    {
        string localVersion = GetVersion(local);
        string remoteVersion = GetVersion(remote);
        if (localVersion == ":err" || remoteVersion == ":err")
        {
            return false;
        }

        return VersionComparer.IsOlder(localVersion, remoteVersion);
    }

    private static void TryDownload(string url, string path)
    {
        try
        {
            NetworkService.DownloadFile(url, path);
        }
        catch
        {
            // Add-on installation is best effort.
        }
    }

    private static (string[] Installed, string[] Remote) GetServerItems(
        string relativeUrl,
        string key,
        string[] installed
    )
    {
        try
        {
            string json = NetworkService.DownloadString(AppConfig.Url + relativeUrl);
            using JsonDocument document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty(key, out JsonElement items))
            {
                return (installed, []);
            }

            List<string> remoteItems = [];
            foreach (JsonElement item in items.EnumerateArray())
            {
                if (!ReadBool(item, "jest"))
                {
                    continue;
                }

                if (ReadBool(item, "mod") && !DeveloperService.IsDeveloperMode)
                {
                    continue;
                }

                string name = ReadString(item, "name");
                string version = ReadString(item, "v");
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }

                remoteItems.Add(name + "-" + version);
            }

            string[] remote = remoteItems
                .Except(installed, StringComparer.Ordinal)
                .ToArray();
            return (installed, remote);
        }
        catch
        {
            return (installed, []);
        }
    }

    private static bool ReadBool(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out JsonElement value))
        {
            return false;
        }

        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.String => string.Equals(
                value.GetString(),
                "true",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => false,
        };
    }

    private static string ReadString(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out JsonElement value))
        {
            return string.Empty;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : value.ToString();
    }
}
