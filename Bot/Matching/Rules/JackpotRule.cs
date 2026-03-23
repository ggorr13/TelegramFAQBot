using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public sealed class JackpotRule : IIntentRule
{
    public Dictionary<AnswerKey, Dictionary<int, string[]>> ElasticMap = new();
    
    
    
    public AnswerKey Key => AnswerKey.Jackpot;

    public int MatchScore(string text)
    {
        int score = 0;

        // strong keywords
        if (text.Contains("ջեքփոթ"))
            score += 10;

        if (text.Contains("կուտակային") || text.Contains("ֆոնդ"))
            score += 6;

        return score;
    }
}
