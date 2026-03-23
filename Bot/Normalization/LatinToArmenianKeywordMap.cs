namespace TelegramFaqBot.Bot.Normalization;

public sealed class LatinToArmenianKeywordMap
{
    // “everyday variants” focus: not perfect transliteration, but practical
    private static readonly Dictionary<string, string> Map =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // Prefer full tokens (token-based mapping removes ordering issues)
            ["hetadzgvac"] = "հետաձգված",
            ["hetadzgvel"] = "հետաձգվել",
            ["hetadzg"]    = "հետաձգ",

            ["yndhatvats"] = "ընդհատված",
            ["yndhatvel"]  = "ընդհատվել",
            ["yndhatv"]    = "ընդհատ",

            ["friendly"]   = "friendly",

            ["jekpot"]     = "ջեքփոթ",
            ["jackpot"]    = "ջեքփոթ",

            ["kumtakayin"] = "կուտակային",
            ["fond"]       = "ֆոնդ",

            ["namak"]      = "նամակ",
            ["tsanuc"]     = "ծանուց",
            ["email"]      = "էլփոստ",
            ["heraxos"]    = "հեռախոս",

            ["odds"]       = "գործակից",
            ["jam"]        = "ժամ",

            ["24"]         = "24",
            ["1"]          = "1",
        };

    public string ConvertToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return token;

        // if already Armenian, keep as-is
        if (token.Any(IsArmenianLetter))
            return token;

        return Map.TryGetValue(token, out var mapped) ? mapped : token;
    }

    private static bool IsArmenianLetter(char c)
        => c >= '\u0531' && c <= '\u0587';
}
