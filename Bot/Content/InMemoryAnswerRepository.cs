namespace TelegramFaqBot.Bot.Content;

public sealed class InMemoryAnswerRepository : IAnswerRepository
{
    private static readonly Dictionary<AnswerKey, string> Answers = new()
    {
        [AnswerKey.Start] =
            "Բարի գալուստ 👋\nԵս օգնում եմ TotoGaming Sport-ի կանոնակարգից գտնել կարճ պատասխաններ։\nԳրիր /topics։",

        [AnswerKey.Help] =
            "Օգնություն 📌\n" +
            "• /start — սկսել\n" +
            "• /help — օգնություն\n" +
            "• /topics — թեմաներ\n" +
            "Գրիր հարցը հայերեն կամ լատինատառ հայերենով (օր.՝ hetadzgvac xax, jackpot)։",

        [AnswerKey.Topics] =
            "Թեմաներ 📚\n" +
            "1) Հետաձգված խաղ (24 ժամ)\n" +
            "2) Ընդհատված խաղ (24 ժամ)\n" +
            "3) Friendly խաղ (24 ժամից ավել)\n" +
            "4) Ջեքփոթ / Կուտակային ֆոնդ\n" +
            "5) Նամակներ/ծանուցումներ",

        [AnswerKey.Fallback] =
            "Կներեք, հարցը պարզ չի 😕\nՓորձիր այլ ձևով կամ գրիր /topics։",

        [AnswerKey.PostponedUpTo24h] =
            "Եթե իրադարձությունը դեռ չի սկսել և հետաձգվում է ≤ 24 ժամ՝ խաղադրույքները մնում են ուժի մեջ։ 24 ժամ անց՝ խաղադրույքները վերադարձվում են (կամ որոշումը կարող է լինել ըստ կանոնակարգի պայմանների)։",

        [AnswerKey.FriendlyDelayed] =
            "Friendly խաղի դեպքում, եթե հետաձգումը > 24 ժամ է՝ խաղադրույքները հաշվարկվում են «1» գործակցով (կանոնակարգի համաձայն)։",

        [AnswerKey.InterruptedNotFinished24h] =
            "Եթե խաղը ընդհատվել է և 24 ժամվա ընթացքում չի շարունակվել/ավարտվել (կամ չկա պաշտոնական ինֆո)՝ խաղադրույքները հաշվարկվում են «1» գործակցով (կան բացառություններ որոշ մարզաձևերի համար)։",

        [AnswerKey.Jackpot] =
            "Ջեքփոթը (կուտակային ֆոնդ) ակտիվ է, երբ առաջարկված է կայքում։ Օնլայն խաղադրույքների դեպքում շահելու ժամանակ գումարը ավտոմատ փոխանցվում է խաղային հաշվին (կանոնակարգի համաձայն)։",

        [AnswerKey.EmailsNotice] =
            "Գրանցվելով՝ մասնակիցը համաձայնում է ստանալ պարբերական նամակներ/ծանուցումներ իր նշած էլ.փոստին և/կամ հեռախոսահամարին։",
    };

    public string Get(AnswerKey key)
        => Answers.TryGetValue(key, out var text) ? text : Answers[AnswerKey.Fallback];
}
