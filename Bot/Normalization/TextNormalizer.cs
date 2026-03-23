using System.Text;

namespace TelegramFaqBot.Bot.Normalization;

public sealed class TextNormalizer
{
    private readonly LatinToArmenianKeywordMap _map;

    public TextNormalizer(LatinToArmenianKeywordMap map)
    {
        _map = map;
    }

    public string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var lower = input.ToLowerInvariant();
        var cleaned = ReplaceNonLettersWithSpaces(lower);

        var tokens = cleaned
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(_map.ConvertToken);

        return string.Join(' ', tokens);
    }

    private static string ReplaceNonLettersWithSpaces(string text)
    {
        var sb = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            // keep letters/digits/spaces; everything else -> space
            sb.Append(char.IsLetterOrDigit(ch) || ch == ' ' ? ch : ' ');
        }
        return sb.ToString();
    }
}
