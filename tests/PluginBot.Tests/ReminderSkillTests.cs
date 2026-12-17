using PluginBot.Exceptions;
using PluginBot.Skills;
using Xunit;

namespace PluginBot.Tests;

public class ReminderSkillTests
{
    private DateTime _now = new(2026, 12, 8, 14, 0, 0);

    [Fact]
    public void Reminder_FiresOnlyWhenTimeComes()
    {
        var skill = new ReminderSkill(() => _now);
        skill.Execute("напомни ми след 10 минути да пия вода");

        Assert.Empty(skill.CheckDue(_now.AddMinutes(5)));

        var due = skill.CheckDue(_now.AddMinutes(10)).ToList();
        Assert.Single(due);
        Assert.Contains("пия вода", due[0]);

        Assert.Empty(skill.CheckDue(_now.AddMinutes(20)));   // не се повтаря
    }

    [Fact]
    public void Reminder_TimeInThePast_MovesToTomorrow()
    {
        var skill = new ReminderSkill(() => _now);   // 14:00
        var result = skill.Execute("напомни ми в 09:30 да стана");

        Assert.Contains("09:30", result.Message);
        Assert.Empty(skill.CheckDue(_now.AddHours(5)));
        Assert.Single(skill.CheckDue(_now.AddDays(1)));
    }

    [Fact]
    public void Reminder_WithoutTime_ThrowsCustomException()
    {
        var skill = new ReminderSkill(() => _now);

        Assert.Throws<InvalidSkillInputException>(() => skill.Execute("напомни ми да пия вода"));
    }

    [Fact]
    public void Reminder_StateSurvivesSaveAndLoad()
    {
        var first = new ReminderSkill(() => _now);
        first.Execute("напомни ми след 1 час да уча");

        var second = new ReminderSkill(() => _now);
        second.LoadState(first.SaveState());

        Assert.Equal(1, second.ActiveCount);
    }

    [Fact]
    public void Reminder_CorruptedState_ThrowsStorageException()
    {
        var skill = new ReminderSkill(() => _now);

        Assert.Throws<StorageException>(() => skill.LoadState("това не е JSON"));
    }
}
