using PluginBot.Exceptions;
using PluginBot.Interfaces;

namespace PluginBot.Services;

/// <summary>
/// Регистър (списък) на всички умения. Пази ги като List&lt;ISkill&gt; – ОБЩА колекция,
/// в която стоят обекти от напълно различни класове. Това е основата на полиморфизма в проекта.
/// </summary>
public class SkillRegistry
{
    private readonly List<ISkill> _skills = new();

    /// <summary>Само за четене – отвън не може да се добави умение, без да мине през Register().</summary>
    public IReadOnlyList<ISkill> Skills => _skills.AsReadOnly();

    public int Count => _skills.Count;

    public void Register(ISkill skill)
    {
        ArgumentNullException.ThrowIfNull(skill);

        if (_skills.Any(s => s.Name.Equals(skill.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateSkillException(skill.Name);

        _skills.Add(skill);
    }

    public void RegisterRange(IEnumerable<ISkill> skills)
    {
        foreach (ISkill skill in skills)
            Register(skill);
    }

    public ISkill? FindByName(string name) =>
        _skills.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Generic метод: всички умения, които могат нещо (напр. GetSkillsOf&lt;IPersistable&gt;()).</summary>
    public IEnumerable<T> GetSkillsOf<T>() => _skills.OfType<T>();

    /// <summary>LINQ търсене по име или описание.</summary>
    public IEnumerable<ISkill> Search(string term) =>
        _skills.Where(s => s.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || s.Description.Contains(term, StringComparison.OrdinalIgnoreCase))
               .OrderBy(s => s.Name);
}
