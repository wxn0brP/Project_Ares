namespace Ares;

internal static class ProService
{
    public static bool IsLoggedIn { get; private set; }

    public static void Initialize()
    {
        IsLoggedIn = LicenseService.HasValidLicense();
        if (!IsLoggedIn)
        {
            return;
        }

        DeveloperService.Initialize();
    }

    public static void Login()
    {
        IsLoggedIn = LicenseService.RunLoginFlow();
    }
}
