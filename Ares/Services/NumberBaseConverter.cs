namespace Ares;

internal static class NumberBaseConverter
{
    private const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static string FromDecimal(long number, int radix = 0)
    {
        if (radix == 0)
        {
            radix = Digits.Length;
        }

        if (radix < 2 || radix > Digits.Length)
        {
            throw new ArgumentException($"The radix must be between 2 and {Digits.Length}.");
        }

        if (number == 0)
        {
            return "0";
        }

        bool negative = number < 0;
        long current = Math.Abs(number);
        char[] buffer = new char[64];
        int index = buffer.Length - 1;

        while (current != 0)
        {
            buffer[index--] = Digits[(int)(current % radix)];
            current /= radix;
        }

        string result = new(buffer, index + 1, buffer.Length - index - 1);
        return negative ? "-" + result : result;
    }

    public static decimal ToDecimal(string number, int radix = 0)
    {
        if (radix == 0)
        {
            radix = Digits.Length;
        }

        if (radix < 2 || radix > Digits.Length)
        {
            throw new ArgumentException($"The radix must be between 2 and {Digits.Length}.");
        }

        if (string.IsNullOrEmpty(number))
        {
            return 0;
        }

        string normalized = number.ToUpperInvariant();
        decimal result = 0;
        decimal multiplier = 1;

        for (int i = normalized.Length - 1; i >= 0; i--)
        {
            char current = normalized[i];
            if (i == 0 && current == '-')
            {
                result = -result;
                break;
            }

            int digit = Digits.IndexOf(current);
            if (digit == -1)
            {
                throw new ArgumentException("Invalid character in the provided number.", nameof(number));
            }

            result += digit * multiplier;
            multiplier *= radix;
        }

        return result;
    }
}
