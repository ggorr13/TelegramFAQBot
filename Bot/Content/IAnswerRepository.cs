namespace TelegramFaqBot.Bot.Content;

public interface IAnswerRepository
{
    string Get(AnswerKey key);
}
