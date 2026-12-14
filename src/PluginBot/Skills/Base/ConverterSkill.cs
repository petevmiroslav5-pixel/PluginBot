using System.Globalization;
using System.Text.RegularExpressions;
using PluginBot.Exceptions;
using PluginBot.Models;

namespace PluginBot.Skills.Base;

/// <summary>
/// Второ ниво в йерархията: BaseSkill → ConverterSkill → CurrencyConverterSkill / TemperatureConverterSkill.
///
/// Всички конвертори разбират едно и също изречение: „ЧИСЛО МЯРКА в МЯРКА“
/// („100 лева в евро“, „36.6 c в f“). Разпознаването е написано ВЕДНЪЖ тук,
/// а наследниците казват само кои мерки познават и как се смята.
/// </summary>
public abstract class ConverterSkill : BaseSkill
{
    // число (може с минус и десетична точка/запетая), мярка, „в/във/към/to/in“, мярка
    private static readonly Regex ConversionPattern = new(
        @"(-?\d+(?:[.,]\d+)?)\s*([^\s\d]+)\s+(?:в|във|към|to|in)\s+([^\s\d]+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    protected ConverterSkill(string name, string description)
        : base(name, description)
    {
    }

    /// <summary>Конверторите са много конкретни, затова имат висок приоритет.</summary>
    public override int Priority => 10;

    /// <summary>OVERRIDE: не гледаме ключови думи, а дали изречението пасва на шаблона И мерките са наши.</summary>
    public override bool CanHandle(string input) => TryParse(input, out _, out _, out _);

    protected override SkillResult Handle(string input)
    {
        if (!TryParse(input, out double amount, out string from, out string to))
            throw new InvalidSkillInputException(Name, $"Не разбрах какво да превърна. Пример: {GetExamples().First()}");

        double result = Convert(amount, from, to);
        return SkillResult.Ok(FormatResult(amount, from, result, to));
    }

    private bool TryParse(string input, out double amount, out string fromUnit, out string toUnit)
    {
        amount = 0;
        fromUnit = toUnit = "";

        Match match = ConversionPattern.Match(input.ToLowerInvariant());
        if (!match.Success)
            return false;

        string? from = NormalizeUnit(match.Groups[2].Value.Trim('.', ',', '?', '!'));
        string? to = NormalizeUnit(match.Groups[3].Value.Trim('.', ',', '?', '!'));
        if (from is null || to is null)
            return false;

        amount = double.Parse(match.Groups[1].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
        fromUnit = from;
        toUnit = to;
        return true;
    }

    /// <summary>АБСТРАКТНО: „лева“ → „BGN“; непозната мярка → null.</summary>
    protected abstract string? NormalizeUnit(string rawUnit);

    /// <summary>АБСТРАКТНО: самото пресмятане.</summary>
    protected abstract double Convert(double amount, string fromUnit, string toUnit);

    /// <summary>ВИРТУАЛНО: как изглежда отговорът. Температурният конвертор го презаписва.</summary>
    protected virtual string FormatResult(double amount, string fromUnit, double result, string toUnit) =>
        $"{amount:0.##} {fromUnit} = {result:0.##} {toUnit}";
}
