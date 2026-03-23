using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TelegramFaqBot.Bot.Logging;
using TelegramFaqBot.Bot.Matching;
using TelegramFaqBot.Bot.Normalization;
using TelegramFaqBot.Routing;

namespace TelegramFaqBot.Bot;

public sealed class BotHost
{
    private readonly TelegramBotClient _bot;
    private readonly CommandRouter _router;
    private readonly TextNormalizer _normalizer;
    private readonly IntentMatcher _matcher;
    private readonly ILogger _logger;

    public BotHost(
        TelegramBotClient bot,
        CommandRouter router,
        TextNormalizer normalizer,
        IntentMatcher matcher,
        ILogger logger)
    {
        _bot = bot;
        _router = router;
        _normalizer = normalizer;
        _matcher = matcher;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        using var cts = new CancellationTokenSource();

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = new[] { UpdateType.Message }
        };

        _bot.StartReceiving(HandleUpdateAsync, HandleErrorAsync, receiverOptions, cts.Token);

        var me = await _bot.GetMe();
        _logger.Info($"Bot started: @{me.Username}");
        _logger.Info("Press ENTER to stop.");

        Console.ReadLine();
        cts.Cancel();
    }

    private async Task HandleUpdateAsync(ITelegramBotClient client, Update update, CancellationToken ct)
    {
        if (update.Message?.Text is null) return;

        var chatId = update.Message.Chat.Id;
        var rawText = update.Message.Text;

        _logger.Info($"Incoming chat:{chatId} text:{rawText}");

        // 1) Commands
        if (_router.TryHandle(rawText.Trim(), out var cmdReply))
        {
            await client.SendMessage(chatId, cmdReply, cancellationToken: ct);
            return;
        }

        // 2) Normalize
        var normalized = _normalizer.Normalize(rawText);

        // 3) Match intent / answer
        var reply = _matcher.GetBestAnswer(normalized);

        await client.SendMessage(chatId, reply, cancellationToken: ct);
    }

    private Task HandleErrorAsync(ITelegramBotClient client, Exception exception, CancellationToken ct)
    {
        _logger.Error(exception.ToString());
        return Task.CompletedTask;
    }
}
