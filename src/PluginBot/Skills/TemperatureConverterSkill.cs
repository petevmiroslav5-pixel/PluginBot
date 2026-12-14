using PluginBot.Exceptions;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>Трето ниво: BaseSkill → ConverterSkill → TemperatureConverterSkill.</summary>
public class TemperatureConverterSkill : ConverterSkill
{
    private const double AbsoluteZeroCelsius = -273.15;

    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["c"] = "C", ["°c"] = "C", ["с"] = "C", ["°с"] = "C",   // латинско и кирилско „с“
        ["целзий"] = "C", ["целзия"] = "C", ["градуса"] = "C",
        ["f"] = "F", ["°f"] = "F", ["фаренхайт"] = "F", ["фаренхайта"] = "F",
        ["k"] = "K", ["келвин"] = "K", ["келвина"] = "K",
    };

    public TemperatureConverterSkill()
        : base("Температура", "Превръща градуси между Целзий (C), Фаренхайт (F) и Келвин (K)")
    {
    }

    protected override string? NormalizeUnit(string rawUnit) =>
        Aliases.TryGetValue(rawUnit.ToLowerInvariant(), out string? unit) ? unit : null;

    protected override double Convert(double amount, string fromUnit, string toUnit)
    {
        double celsius = fromUnit switch
        {
            "C" => amount,
            "F" => (amount - 32) * 5 / 9,
            "K" => amount + AbsoluteZeroCelsius,
            _ => throw new InvalidSkillInputException(Name, $"Непозната мярка {fromUnit}.")
        };

        if (celsius < AbsoluteZeroCelsius)
            throw new InvalidSkillInputException(Name, "Това е под абсолютната нула (-273.15 °C)! Физиката не позволява.");

        return toUnit switch
        {
            "C" => celsius,
            "F" => celsius * 9 / 5 + 32,
            "K" => celsius - AbsoluteZeroCelsius,
            _ => throw new InvalidSkillInputException(Name, $"Непозната мярка {toUnit}.")
        };
    }

    /// <summary>OVERRIDE на виртуалния метод от ConverterSkill – добавя ° и забавен коментар.</summary>
    protected override string FormatResult(double amount, string fromUnit, double result, string toUnit)
    {
        string unitSign(string u) => u == "K" ? " K" : $" °{u}";
        double celsius = toUnit == "C" ? result : fromUnit == "C" ? amount : double.NaN;

        string comment = celsius switch
        {
            >= 35 => " Жега! Пий вода.",
            <= 0 => " Брр, студено е!",
            _ => ""
        };

        return $"{amount:0.##}{unitSign(fromUnit)} = {result:0.##}{unitSign(toUnit)}.{comment}";
    }

    public override IEnumerable<string> GetExamples() =>
        new[] { "36.6 c в f", "100 f в c" };
}
