using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching.Rules;

public class ElasticScoreRule: IIntentRule
{
    public AnswerKey Key { get; }
    
    public int MatchScore(string normalizedText)
    {
        throw new NotImplementedException();
    }
}