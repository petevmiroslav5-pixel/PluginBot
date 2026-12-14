using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>Трето ниво: BaseSkill → ConverterSkill → CurrencyConverterSkill.</summary>
public class CurrencyConverterSkill : ConverterSkill
{
    // Колко единици от валутата струва 1 евро. Курсът на лева е фиксираният;
    // останалите са ПРИМЕРНИ (за истински курсове виж бонуса с HttpClient в ръководството).
    private static readonly Dictionary<string, double> RatesPerEuro = new()
    {
        ["EUR"] = 1.0,
        ["BGN"] = 1.95583,
        ["USD"] = 1.16,
        ["GBP"] = 0.86,
        ["CHF"] = 0.93,
        ["RON"] = 5.08,
    };

    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["eur"] = "EUR", ["евро"] = "EUR", ["€"] = "EUR",
        ["bgn"] = "BGN", ["лв"] = "BGN", ["лев"] = "BGN", ["лева"] = "BGN",
        ["usd"] = "USD", ["$"] = "USD", ["долар"] = "USD", ["долара"] = "USD", ["долари"] = "USD",
        ["gbp"] = "GBP", ["£"] = "GBP", ["паунд"] = "GBP", ["паунда"] = "GBP", ["паунди"] = "GBP",
        ["chf"] = "CHF", ["франк"] = "CHF", ["франка"] = "CHF", ["франкове"] = "CHF",
        ["ron"] = "RON", ["лея"] = "RON", ["леи"] = "RON",
    };

    public CurrencyConverterSkill()
        : base("Валути", "Превръща суми между EUR, BGN, USD, GBP, CHF и RON")
    {
    }

    protected override string? NormalizeUnit(string rawUnit) =>
        Aliases.TryGetValue(rawUnit.ToLowerInvariant(), out string? code) ? code : null;

    protected override double Convert(double amount, string fromUnit, string toUnit) =>
        amount / RatesPerEuro[fromUnit] * RatesPerEuro[toUnit];

    public override IEnumerable<string> GetExamples() =>
        new[] { "колко са 100 лева в евро", "50 usd в eur" };
}
