namespace M03.DataDriven;

public static class RomanNumeral
{
    private static readonly (int Value, string Symbol)[] Map =
    [
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ];

    public static string ToRoman(int value)
    {
        if (value is < 1 or > 3999)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value), value, "Roma rakamları yalnızca 1..3999 aralığını destekler.");
        }

        var result = new System.Text.StringBuilder();
        foreach (var (amount, symbol) in Map)
        {
            while (value >= amount)
            {
                result.Append(symbol);
                value -= amount;
            }
        }

        return result.ToString();
    }

    public static int Parse(string roman)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(roman);

        var index = 0;
        var total = 0;

        foreach (var (amount, symbol) in Map)
        {
            while (index + symbol.Length <= roman.Length &&
                   roman.AsSpan(index, symbol.Length).SequenceEqual(symbol))
            {
                total += amount;
                index += symbol.Length;
            }
        }

        if (index != roman.Length)
        {
            throw new FormatException($"Geçersiz Roma rakamı: '{roman}'.");
        }

        return total;
    }
}
