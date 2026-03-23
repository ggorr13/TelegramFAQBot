using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public sealed class PostponedUpTo24hRule : IIntentRule
{
    public AnswerKey Key => AnswerKey.PostponedUpTo24h;

    public int MatchScore(string text)
    {
        int score = 0;

        // strong signals
        if (text.Contains("հետաձգ"))
            score += 10;

        // helpful context
        if (text.Contains("24") || text.Contains("ժամ"))
            score += 2;

        // avoid matching too broadly
        if (score == 0) return 0;

        return score;
    }
}
