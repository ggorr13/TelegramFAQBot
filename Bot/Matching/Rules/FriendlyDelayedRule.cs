using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public sealed class FriendlyDelayedRule : IIntentRule
{
    public AnswerKey Key => AnswerKey.FriendlyDelayed;

    public int MatchScore(string text)
    {
        int score = 0;

        if (text.Contains("friendly"))
            score += 10;

        if (text.Contains("24") && text.Contains("ժամ"))
            score += 2;

        return score;
    }
}
