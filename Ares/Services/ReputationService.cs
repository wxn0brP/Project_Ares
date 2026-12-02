namespace Ares;

internal static class ReputationService
{
    private const string VisitKey = "46";
    private const string ReputationKey = "25";

    public static long Score { get; private set; }

    public static void Initialize()
    {
        try
        {
            string stored = ReadScore();
            if (!string.IsNullOrEmpty(stored))
            {
                Score = long.Parse(stored);
            }
        }
        catch
        {
            Score = 0;
        }

        IncrementVisitCount();
    }

    public static void WriteScore()
    {
        if (!Directory.Exists(AppPaths.DataDirectory))
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
        }

        string encoded = LegacyXorCipher.Transform(Score.ToString(), ReputationKey);
        File.WriteAllText(Path.Combine(AppPaths.DataDirectory, "rep.txt"), encoded);
    }

    private static void IncrementVisitCount()
    {
        string visitsPath = Path.Combine(AppPaths.DataDirectory, "i.txt");
        if (File.Exists(visitsPath))
        {
            string decoded = LegacyXorCipher.Transform(File.ReadAllText(visitsPath), VisitKey);
            int visits = 0;
            if (int.TryParse(decoded, out int parsed))
            {
                visits = parsed + 1;
            }

            if (visits > 100)
            {
                visits = 0;
                Score++;
                WriteScore();
            }

            File.WriteAllText(
                visitsPath,
                LegacyXorCipher.Transform(visits.ToString(), VisitKey)
            );
            return;
        }

        if (!Directory.Exists(AppPaths.DataDirectory))
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
        }

        File.WriteAllText(visitsPath, LegacyXorCipher.Transform("1", VisitKey));
    }

    private static string ReadScore()
    {
        string path = Path.Combine(AppPaths.DataDirectory, "rep.txt");
        if (!File.Exists(path))
        {
            return string.Empty;
        }

        string[] lines = File.ReadAllLines(path);
        return LegacyXorCipher.Transform(lines[0], ReputationKey);
    }
}
