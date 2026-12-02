namespace Ares;

internal sealed class KdCipherException : Exception
{
    public KdCipherException(string message)
        : base(message) { }
}

internal static class KdCipher
{
    private static readonly char[] Alphabet =
    {
        ' ',
        'A',
        'a',
        'B',
        'b',
        'C',
        'c',
        'D',
        'd',
        'E',
        'e',
        'F',
        'f',
        'G',
        'g',
        'H',
        'h',
        'I',
        'i',
        'J',
        'j',
        'K',
        'k',
        'L',
        'l',
        'M',
        'm',
        'N',
        'n',
        'O',
        'o',
        'P',
        'p',
        'Q',
        'q',
        'R',
        'r',
        'S',
        's',
        'T',
        't',
        'U',
        'u',
        'V',
        'v',
        'W',
        'w',
        'X',
        'x',
        'Y',
        'y',
        'Z',
        'z',
        '1',
        '2',
        '3',
        '4',
        '5',
        '6',
        '7',
        '8',
        '9',
        '0',
        '!',
        '@',
        '#',
        '$',
        '%',
        '^',
        '&',
        '*',
        '(',
        ')',
        '.',
        ',',
        '/',
        '?',
        '<',
        '>',
        '[',
        ']',
        '{',
        '}',
        '+',
        '-',
        '_',
        '=',
        ':',
        ';',
        '`',
        '~',
        '\\',
        '|',
        '"',
        'Ą',
        'Ę',
        'Ł',
        'Ó',
        'Ś',
        'Ż',
        'Ź',
        'Ć',
        'Ń',
        'ą',
        'ę',
        'ł',
        'ó',
        'ś',
        'ż',
        'ź',
        'ć',
        'ń',
        '\'',
    };

    public static string Encode(string content)
    {
        string normalized = content.Replace("\n", "/r/n/m");
        char[] characters = normalized.ToCharArray();
        Random random = new();

        int offset = random.Next(3, Alphabet.Length - 1);
        string result = FormatOffset(offset);

        foreach (char character in characters)
        {
            offset++;
            int index = IndexOf(character) + offset;
            while (index > Alphabet.Length - 1)
            {
                index -= Alphabet.Length;
            }

            result += Alphabet[index];
        }

        return Permute(result);
    }

    public static string Decode(string content)
    {
        if (content.Length <= 3)
        {
            throw new KdCipherException("invalid text");
        }

        string permuted = Permute(content);
        string prefix = permuted[..3];
        if (!int.TryParse(prefix, out int offset))
        {
            throw new KdCipherException("invalid text " + prefix);
        }

        char[] characters = permuted.ToCharArray();
        string result = string.Empty;

        for (int i = 3; i < characters.Length; i++)
        {
            offset++;
            int index = IndexOf(characters[i]) - offset;
            while (index < 0)
            {
                index += Alphabet.Length;
            }

            result += Alphabet[index];
        }

        return result.Replace("/r/n/m", "\r\n");
    }

    private static int IndexOf(char character)
    {
        int index = 0;
        while (character != Alphabet[index])
        {
            index++;
            if (index > Alphabet.Length - 1)
            {
                return 0;
            }
        }

        return index;
    }

    private static string Permute(string text)
    {
        if (text.Length < 5)
        {
            return text;
        }

        char[] characters = text.ToCharArray();
        Swap(characters, 0, 2);
        Swap(characters, 1, 3);

        for (int i = 5; i < characters.Length; i += 3)
        {
            Swap(characters, i, i - 1);
        }

        return new string(characters);
    }

    private static void Swap(char[] characters, int first, int second)
    {
        (characters[first], characters[second]) = (characters[second], characters[first]);
    }

    private static string FormatOffset(int offset)
    {
        string result = offset.ToString();
        if (offset < 10)
        {
            result = "0" + result;
        }

        if (offset < 100)
        {
            result = "0" + result;
        }

        return result;
    }
}
