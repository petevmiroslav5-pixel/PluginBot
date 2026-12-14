using System.Text.RegularExpressions;
using PluginBot.Helpers;
using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>
/// СИМУЛИРАНА прогноза за времето (работи без интернет – важно за презентация в клас).
/// Една и съща дата + град дава винаги една и съща прогноза, за да изглежда правдоподобно.
/// </summary>
public class WeatherSkill : BaseSkill
{
    // Средна дневна температура по месеци за България (януари … декември)
    private static readonly int[] MonthlyAverage = { 1, 3, 8, 13, 18, 22, 25, 25, 20, 14, 8, 3 };

    private static readonly string[] Conditions =
        { "слънчево", "предимно слънчево", "облачно", "дъжд", "мъгла", "ветровито" };

    private static readonly Regex CityPattern = new(@"(?:\sв|\sвъв|\sза|\sin)\s+([\p{L}\- ]+)$", RegexOptions.Compiled);

    private readonly Func<DateTime> _clock;

    public WeatherSkill() : this(() => DateTime.Now)
    {
    }

    public WeatherSkill(Func<DateTime> clock)
        : base("Времето", "Симулирана прогноза за времето в избран град",
               "времето", "прогноз", "weather", "вали ли")
    {
        _clock = clock;
    }

    // По-конкретно от „Час и дата“ („какво е времето днес“ е за времето, не за часа)
    public override int Priority => 6;

    protected override SkillResult Handle(string input)
    {
        string city = ExtractCity(input);
        DateTime today = _clock().Date;

        int seed = StableHash(city.ToLowerInvariant() + today.ToString("yyyyMMdd"));
        int temperature = MonthlyAverage[today.Month - 1] + seed % 9 - 4;   // ±4 градуса
        string condition = Conditions[seed % Conditions.Length];

        string advice = (temperature, condition) switch
        {
            (_, "дъжд") => "Вземи чадър!",
            (<= 3, _) => "Облечи се дебело и сложи шапка.",
            (>= 28, _) => "Сложи слънцезащитен крем.",
            _ => "Приятен ден!"
        };

        return SkillResult.Ok($"{city}: {temperature}°C, {condition}. {advice} (симулирана прогноза)");
    }

    private static string ExtractCity(string input)
    {
        string cleaned = input.Trim().TrimEnd('?', '!', '.');
        Match match = CityPattern.Match(" " + cleaned.ToLowerInvariant());
        string city = match.Success ? match.Groups[1].Value.Trim() : "софия";

        // „времето днес“ – „днес“ не е град
        if (city is "днес" or "утре" or "today")
            city = "софия";

        return string.Join(' ', city.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(TextHelper.Capitalize));
    }

    /// <summary>
    /// Собствен хеш, защото string.GetHashCode() дава различни числа при всяко стартиране.
    /// </summary>
    private static int StableHash(string text) =>
        text.Aggregate(17, (hash, c) => unchecked(hash * 31 + c)) & int.MaxValue; // & int.MaxValue маха знака минус

    public override IEnumerable<string> GetExamples() => new[] { "какво е времето в Пловдив", "weather in Varna" };
}
