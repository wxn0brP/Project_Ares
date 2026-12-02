using System.Text.Json;

namespace Ares;

internal sealed record LicenseCheckResult(bool Success, bool HasLicense, long Expiry);

internal static class LicenseService
{
    public static bool HasValidLicense()
    {
        return CredentialStore.ReadLicenseExpiry() > DateTimeOffset.Now.ToUnixTimeMilliseconds();
    }

    public static bool RunLoginFlow()
    {
        LoginForm? form = null;
        FormRunner.RunAndWait(() =>
        {
            form = new LoginForm();
            Application.Run(form);
        });

        return form?.Verified ?? false;
    }

    public static LicenseCheckResult Verify(string login, string password)
    {
        try
        {
            string query =
                "konto-key/?l="
                + Uri.EscapeDataString(login)
                + "&h="
                + Uri.EscapeDataString(password);
            string response = NetworkService.DownloadString(AppConfig.ApiUrl + query);

            using JsonDocument document = JsonDocument.Parse(response);
            JsonElement root = document.RootElement;

            if (!root.TryGetProperty("err", out JsonElement errorElement)
                || errorElement.ToString() != "0")
            {
                return new LicenseCheckResult(false, false, 0);
            }

            if (!root.TryGetProperty("akt", out JsonElement expiryElement))
            {
                return new LicenseCheckResult(false, false, 0);
            }

            long expiry = expiryElement.ValueKind switch
            {
                JsonValueKind.Number => expiryElement.GetInt64(),
                JsonValueKind.String => long.TryParse(expiryElement.GetString(), out long parsed)
                    ? parsed
                    : 0,
                _ => 0,
            };

            bool hasLicense = expiry > DateTimeOffset.Now.ToUnixTimeMilliseconds();
            return new LicenseCheckResult(true, hasLicense, expiry);
        }
        catch
        {
            return new LicenseCheckResult(false, false, 0);
        }
    }
}
