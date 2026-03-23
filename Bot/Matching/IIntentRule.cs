using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching;

public interface IIntentRule
{
    int MatchScore(string normalizedText);
    AnswerKey Key { get; }
}
