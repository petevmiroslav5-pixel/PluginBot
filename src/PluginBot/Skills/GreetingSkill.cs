using PluginBot.Helpers;
using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>Поздрави и учтивост. Най-нисък приоритет: „здравей, разкажи виц“ отива при шегите.</summary>
public class GreetingSkill : BaseSkill
{
    private readonly Func<DateTime> _clock;

    public GreetingSkill() : this(() => DateTime.Now)
    {
    }

    public GreetingSkill(Func<DateTime> clock)
        : base("Поздрави", "Поздравява и води учтив разговор",
               "здравей", "здрасти", "здрасте", "привет", "добро утро", "добър ден", "добър вечер",
               "как си", "благодаря", "мерси", "чао", "hello", "hi", "hey", "thanks", "bye")
    {
        _clock = clock;
    }

    public override int Priority => 1;

    protected override SkillResult Handle(string input)
    {
        string text = TextHelper.Normalize(input);

        if (text.Contains("как си"))
            return SkillResult.Ok("Супер съм – току-що научих нов виц! А ти как си?");
        if (TextHelper.ContainsKeyword(text, new[] { "благодар", "мерси", "thanks" }))
            return SkillResult.Ok("Няма защо! За това съм тук.");
        if (TextHelper.ContainsKeyword(text, new[] { "чао", "bye" }))
            return SkillResult.Ok("Чао! Напиши /изход, когато искаш да ме затвориш.");

        int hour = _clock().Hour;
        string greeting = hour switch
        {
            < 5 => "Още си буден? Добра нощ",
            < 12 => "Добро утро",
            < 18 => "Добър ден",
            _ => "Добър вечер"
        };
        return SkillResult.Ok($"{greeting}! Аз съм бот с плъгини. Напиши „помощ“, за да видиш какво мога.");
    }

    public override IEnumerable<string> GetExamples() => new[] { "здравей", "как си" };
}
