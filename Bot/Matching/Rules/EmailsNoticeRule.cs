using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public sealed class EmailsNoticeRule : IIntentRule
{
    public AnswerKey Key => AnswerKey.EmailsNotice;

    public int MatchScore(string text)
    {
        int score = 0;

        if (text.Contains("նամակ") || text.Contains("ծանուց") || text.Contains("էլփոստ") || text.Contains("հեռախոս"))
            score += 10;

        return score;
    }
}
