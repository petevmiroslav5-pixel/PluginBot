using System.Text.RegularExpressions;
using PluginBot.Exceptions;
using PluginBot.Helpers;
using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>
/// Трето ниво: BaseSkill → StatefulSkill&lt;List&lt;Reminder&gt;&gt; → ReminderSkill.
/// Реализира НЯКОЛКО интерфейса: ISkill (през BaseSkill), IPersistable (през StatefulSkill) и ITimedSkill.
/// </summary>
public class ReminderSkill : StatefulSkill<List<Reminder>>, ITimedSkill
{
    private static readonly Regex RelativeTime = new(
        @"(?:след|in)\s+(\d+)\s*(секунд\w*|сек|second\w*|sec|минут\w*|мин|min\w*|час\w*|hour\w*)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ExactTime = new(
        @"(?:\sв|\sat)\s+(\d{1,2}):(\d{2})", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ReminderText = new(
        @"(?:^|\s)(?:да|to)\s+(.+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Таймерът проверява напомнянията от друга нишка – затова пазим списъка с lock.
    private readonly object _sync = new();
    private readonly Func<DateTime> _clock;

    public ReminderSkill() : this(() => DateTime.Now)
    {
    }

    public ReminderSkill(Func<DateTime> clock)
        : base("Напомняния", "Запомня задачи и напомня в точния момент (пази ги и след рестарт)",
               "напомн", "remind", "reminders")
    {
        _clock = clock;
    }

    // „напомни ми след 2 часа“ съдържа „час“, но е за напомняния, не за „Час и дата“
    public override int Priority => 8;

    protected override SkillResult Handle(string input)
    {
        string text = TextHelper.Normalize(input);

        if (TextHelper.ContainsKeyword(text, new[] { "изчисти", "изтрий", "clear" }))
            return ClearDone();

        if (text is "напомняния" or "reminders" || TextHelper.ContainsKeyword(text, new[] { "покажи", "списък", "list" }))
            return ListReminders();

        return AddReminder(input);
    }

    private SkillResult AddReminder(string input)
    {
        DateTime now = _clock();
        DateTime? due = ParseDueTime(input, now);
        if (due is null)
            throw new InvalidSkillInputException(Name,
                "Кога да ти напомня? Пример: „напомни ми след 10 минути да пия вода“ или „напомни ми в 18:30 да се обадя“.");

        string text = ParseText(input);

        Reminder reminder;
        try
        {
            reminder = new Reminder(text, due.Value);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidSkillInputException(Name, ex.Message);
        }

        lock (_sync)
        {
            State.Add(reminder);
        }

        return SkillResult.Ok($"Добре! Ще ти напомня в {due:HH:mm:ss}: {reminder.Text}");
    }

    private static DateTime? ParseDueTime(string input, DateTime now)
    {
        Match relative = RelativeTime.Match(input);
        if (relative.Success)
        {
            int amount = int.Parse(relative.Groups[1].Value);
            string unit = relative.Groups[2].Value.ToLowerInvariant();

            return unit switch
            {
                _ when unit.StartsWith("сек") || unit.StartsWith("sec") => now.AddSeconds(amount),
                _ when unit.StartsWith("мин") || unit.StartsWith("min") => now.AddMinutes(amount),
                _ => now.AddHours(amount)
            };
        }

        Match exact = ExactTime.Match(" " + input);
        if (exact.Success)
        {
            int hour = int.Parse(exact.Groups[1].Value);
            int minute = int.Parse(exact.Groups[2].Value);
            if (hour > 23 || minute > 59)
                return null;

            DateTime due = now.Date.AddHours(hour).AddMinutes(minute);
            return due <= now ? due.AddDays(1) : due;   // вече е минало → утре
        }

        return null;
    }

    private static string ParseText(string input)
    {
        Match match = ReminderText.Match(input);
        if (match.Success)
            return match.Groups[1].Value.Trim();

        // Няма „да …“ – вземаме каквото остане след махане на командата и времето.
        string rest = RelativeTime.Replace(input, "");
        rest = ExactTime.Replace(" " + rest, "");
        rest = Regex.Replace(rest, @"напомни( ми)?|remind( me)?", "", RegexOptions.IgnoreCase).Trim();
        return rest.Length > 0 ? rest : "Напомняне!";
    }

    private SkillResult ListReminders()
    {
        List<Reminder> active;
        lock (_sync)
        {
            active = State.Where(r => !r.IsDone).OrderBy(r => r.DueAt).ToList();
        }

        if (active.Count == 0)
            return SkillResult.Ok("Нямаш активни напомняния.");

        var lines = active.Select((r, i) => $"  {i + 1}. {r}");
        return SkillResult.Ok("Твоите напомняния:" + Environment.NewLine + string.Join(Environment.NewLine, lines));
    }

    private SkillResult ClearDone()
    {
        int removed;
        lock (_sync)
        {
            removed = State.RemoveAll(r => r.IsDone);
        }
        return SkillResult.Ok($"Изтрих {removed} изпълнени напомняния.");
    }

    /// <summary>ITimedSkill: връща напомнянията, чийто час е дошъл, и ги маркира като изпълнени.</summary>
    public IEnumerable<string> CheckDue(DateTime now)
    {
        lock (_sync)
        {
            List<Reminder> due = State.Where(r => r.IsDue(now)).ToList();
            due.ForEach(r => r.MarkDone());
            return due.Select(r => $"НАПОМНЯНЕ: {r.Text}").ToList();
        }
    }

    /// <summary>Колко активни напомняния има (за тестове и статистика).</summary>
    public int ActiveCount
    {
        get
        {
            lock (_sync)
            {
                return State.Count(r => !r.IsDone);
            }
        }
    }

    public override IEnumerable<string> GetExamples() => new[]
    {
        "напомни ми след 15 секунди да поздравя публиката",
        "напомни ми в 18:30 да си пусна пералнята",
        "покажи напомнянията"
    };
}
