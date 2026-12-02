namespace Ares;

/// <summary>
/// Keeps the historical XOR based file protection readable. New formats should not use it.
/// </summary>
internal static class LegacyXorCipher
{
    public static string Transform(string data, string key)
    {
        if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(key))
        {
            return string.Empty;
        }

        char[] output = new char[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            output[i] = (char)(data[i] ^ key[i % key.Length]);
        }

        return new string(output);
    }
}
