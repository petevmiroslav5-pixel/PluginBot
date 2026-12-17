using PluginBot.Models;

namespace PluginBot.Services;

/// <summary>Анализ на историята с LINQ: филтриране, групиране, сортиране, търсене.</summary>
public class StatisticsService
{
    /// <summary>Най-използваните умения (GroupBy + OrderByDescending).</summary>
    public IReadOnlyList<SkillUsage> GetTopSkills(IEnumerable<ChatMessage> history, int top = 5) =>
        history
            .Where(m => !m.IsFromUser && m.SkillName is not null)
            .GroupBy(m => m.SkillName!)
            .Select(g => new SkillUsage(g.Key, g.Count()))
            .OrderByDescending(u => u.Count)
            .ThenBy(u => u.SkillName)
            .Take(top)
            .ToList();

    /// <summary>Търсене в историята по дума (най-новите първи).</summary>
    public IReadOnlyList<ChatMessage> Search(IEnumerable<ChatMessage> history, string term) =>
        history
            .Where(m => m.Text.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.Timestamp)
            .ToList();

    /// <summary>
    /// Въпроси, на които НИКОЕ умение не е отговорило – готов списък с идеи за нови плъгини!
    /// Zip съчетава всяко съобщение със следващото: (въпрос, отговор).
    /// </summary>
    public IReadOnlyList<string> GetUnansweredQuestions(IReadOnlyList<ChatMessage> history) =>
        history
            .Zip(history.Skip(1))
            .Where(pair => pair.First.IsFromUser && !pair.Second.IsFromUser && pair.Second.SkillName is null)
            .Select(pair => pair.First.Text)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>В кой час от денонощието се пише най-много.</summary>
    public int? GetBusiestHour(IEnumerable<ChatMessage> history) =>
        history
            .Where(m => m.IsFromUser)
            .GroupBy(m => m.Timestamp.Hour)
            .OrderByDescending(g => g.Count())
            .Select(g => (int?)g.Key)
            .FirstOrDefault();

    public int CountUserMessages(IEnumerable<ChatMessage> history) => history.Count(m => m.IsFromUser);
}
