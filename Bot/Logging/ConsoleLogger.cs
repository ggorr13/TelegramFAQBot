namespace TelegramFaqBot.Bot.Logging;

public sealed class ConsoleLogger : ILogger
{
    public void Info(string msg) => Console.WriteLine($"[{DateTime.UtcNow:O}] INFO  {msg}");
    public void Error(string msg) => Console.WriteLine($"[{DateTime.UtcNow:O}] ERROR {msg}");
}
