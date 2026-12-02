using System.Text.Json;

namespace Ares;

internal static class ModuleConfigProvider
{
    public static string Get()
    {
        return JsonSerializer.Serialize(new
        {
            pro = ProService.IsLoggedIn,
            version = AppConfig.Version,
        });
    }
}
