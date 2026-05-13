public static class ShortCodeGenerator
{
    private const string Chars =
        "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    // Actual Base62 — number ko encode karta hai
    public static string Encode(long number)
    {
        if (number == 0) return "0";
        var result = new Stack<char>();
        while (number > 0)
        {
            result.Push(Chars[(int)(number % 62)]);
            number /= 62;
        }
        return new string(result.ToArray());
    }

    // Unique ID ke liye timestamp + random combine karo
    public static string Generate()
    {
        var seed = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() +
                   Random.Shared.NextInt64(1000);
        return Encode(seed)[^6..]; // Last 6 chars lo
    }

    public static bool IsValidAlias(string alias) =>
        alias.Length >= 3 && alias.Length <= 50 &&
        alias.All(c => char.IsLetterOrDigit(c) || c == '-');
}