using TelegramFaqBot.Bot.Content;

namespace TelegramFaqBot.Routing;

public sealed class CommandRouter
{
    private readonly IAnswerRepository _answers;

    public CommandRouter(IAnswerRepository answers)
    {
        _answers = answers;
    }

    public bool TryHandle(string raw, out string reply)
    {
        reply = raw switch
        {
            "/start"  => _answers.Get(AnswerKey.Start),
            "/help"   => _answers.Get(AnswerKey.Help),
            "/topics" => _answers.Get(AnswerKey.Topics),
            _ => string.Empty
        };

        return !string.IsNullOrEmpty(reply);
    }
}
