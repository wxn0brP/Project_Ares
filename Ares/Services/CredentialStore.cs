namespace Ares;

internal static class CredentialStore
{
    private const string LoginKey = "013";
    private const string PasswordKey = "014";
    private const string LicenseKey = "015";

    public static (string Login, string Password) ReadLogin()
    {
        string path = Path.Combine(AppPaths.DataDirectory, "dane.txt");
        if (!File.Exists(path))
        {
            return (string.Empty, string.Empty);
        }

        string[] lines = File.ReadAllLines(path);
        if (lines.Length < 2)
        {
            return (string.Empty, string.Empty);
        }

        return (
            LegacyXorCipher.Transform(lines[0], LoginKey),
            LegacyXorCipher.Transform(lines[1], PasswordKey)
        );
    }

    public static void WriteLogin(string login, string password)
    {
        EnsureDataDirectory();
        string path = Path.Combine(AppPaths.DataDirectory, "dane.txt");
        File.WriteAllText(
            path,
            LegacyXorCipher.Transform(login, LoginKey)
                + "\n"
                + LegacyXorCipher.Transform(password, PasswordKey)
        );
    }

    public static void DeleteLogin()
    {
        DeleteIfExists(Path.Combine(AppPaths.DataDirectory, "dane.txt"));
    }

    public static long ReadLicenseExpiry()
    {
        string path = Path.Combine(AppPaths.DataDirectory, "LicenseC.txt");
        if (!File.Exists(path))
        {
            return 0;
        }

        string decoded = LegacyXorCipher.Transform(File.ReadAllText(path), LicenseKey);
        return long.TryParse(decoded, out long expiry) ? expiry : 0;
    }

    public static void WriteLicenseExpiry(long expiry)
    {
        EnsureDataDirectory();
        string path = Path.Combine(AppPaths.DataDirectory, "LicenseC.txt");
        File.WriteAllText(path, LegacyXorCipher.Transform(expiry.ToString(), LicenseKey));
    }

    public static void DeleteLicense()
    {
        DeleteIfExists(Path.Combine(AppPaths.DataDirectory, "LicenseC.txt"));
    }

    private static void EnsureDataDirectory()
    {
        if (!Directory.Exists(AppPaths.DataDirectory))
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
        }
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
