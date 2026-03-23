using Telegram.Bot;
using TelegramFaqBot.Bot;
using TelegramFaqBot.Bot.Content;
using TelegramFaqBot.Bot.Logging;
using TelegramFaqBot.Bot.Matching;
using TelegramFaqBot.Bot.Matching.Rules;
using TelegramFaqBot.Bot.Normalization;
using TelegramFaqBot.Routing;

var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
if (string.IsNullOrWhiteSpace(token))
{
    Console.WriteLine("ERROR: Missing TELEGRAM_BOT_TOKEN environment variable.");
    return;
}

// --- Composition Root (manual DI) ---
var logger = new ConsoleLogger();

// Content (single source of truth)
IAnswerRepository answers = new InMemoryAnswerRepository();

// Normalization
var keywordMap = new LatinToArmenianKeywordMap();
var normalizer = new TextNormalizer(keywordMap);

// Intent rules (Plan B: rules do NOT depend on repository)
var rules = new IIntentRule[]
{
    new PostponedUpTo24hRule(),
    new FriendlyDelayedRule(),
    new InterruptedNotFinished24hRule(),
    new JackpotRule(),
    new EmailsNoticeRule(),
};

var matcher = new IntentMatcher(rules, answers);
var router = new CommandRouter(answers);

var botClient = new TelegramBotClient(token);
var host = new BotHost(botClient, router, normalizer, matcher, logger);

await host.RunAsync();
