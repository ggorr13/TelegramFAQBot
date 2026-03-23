namespace TelegramFaqBot.Bot.Logging;

public interface ILogger
{
    void Info(string msg);
    void Error(string msg);
}
