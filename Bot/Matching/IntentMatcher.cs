using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Bot.Matching;

public sealed class IntentMatcher
{
    private readonly IReadOnlyList<IIntentRule> _rules;
    private readonly IAnswerRepository _answers;

    public IntentMatcher(IEnumerable<IIntentRule> rules, IAnswerRepository answers)
    {
        _rules = rules.ToList();
        _answers = answers;
    }

    public string GetBestAnswer(string normalizedText)
    {
        var best = _rules
            .Select(r => (rule: r, score: r.MatchScore(normalizedText)))
            .OrderByDescending(x => x.score)
            .FirstOrDefault();

        return best.score > 0
            ? _answers.Get(best.rule.Key)
            : _answers.Get(AnswerKey.Fallback);
    }
}
