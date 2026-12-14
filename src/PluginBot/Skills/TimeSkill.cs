using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>Казва колко е часът и коя е датата.</summary>
public class TimeSkill : BaseSkill
{
    private static readonly string[] DayNames =
        { "неделя", "понеделник", "вторник", "сряда", "четвъртък", "петък", "събота" };

    private static readonly string[] MonthNames =
        { "януари", "февруари", "март", "април", "май", "юни", "юли", "август",
          "септември", "октомври", "ноември", "декември" };

    private readonly Func<DateTime> _clock;

    public TimeSkill() : this(() => DateTime.Now)
    {
    }

    public TimeSkill(Func<DateTime> clock)
        : base("Час и дата", "Казва точния час, датата и деня от седмицата",
               "час", "дата", "кой ден", "коя дата", "time", "date")
    {
        _clock = clock;
    }

    protected override SkillResult Handle(string input)
    {
        DateTime now = _clock();
        int daysToNewYear = (new DateTime(now.Year + 1, 1, 1) - now.Date).Days;

        return SkillResult.Ok(
            $"Часът е {now:HH:mm}. Днес е {DayNames[(int)now.DayOfWeek]}, " +
            $"{now.Day} {MonthNames[now.Month - 1]} {now.Year} г. До Нова година остават {daysToNewYear} дни.");
    }

    public override IEnumerable<string> GetExamples() => new[] { "колко е часът", "коя дата сме" };
}
