using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public sealed class InterruptedNotFinished24hRule : IIntentRule
{
    public AnswerKey Key => AnswerKey.InterruptedNotFinished24h;

    public int MatchScore(string text)
    {
        int score = 0;

        if (text.Contains("ընդհատ"))
            score += 10;

        if (text.Contains("24") || text.Contains("ժամ"))
            score += 2;

        return score;
    }
}
