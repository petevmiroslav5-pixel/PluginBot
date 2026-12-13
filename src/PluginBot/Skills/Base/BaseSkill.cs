using PluginBot.Exceptions;
using PluginBot.Helpers;
using PluginBot.Interfaces;
using PluginBot.Models;

namespace PluginBot.Skills.Base;

/// <summary>
/// АБСТРАКТЕН базов клас за уменията.
///
/// Защо абстрактен клас, а не само интерфейса ISkill?
///  - ISkill казва КАКВО трябва да може едно умение (договор).
///  - BaseSkill дава ГОТОВ ОБЩ КОД, който иначе бихме копирали във всяко умение:
///    пазене на име/описание, търсене по ключови думи, брояч на използванията,
///    проверка за празен вход. Интерфейсът не може да пази полета, абстрактният клас – може.
///  - Не може да се създаде „new BaseSkill()“ – няма смисъл от „умение изобщо“.
/// </summary>
public abstract class BaseSkill : ISkill
{
    private readonly string[] _keywords;
    private int _usageCount;

    protected BaseSkill(string name, string description, params string[] keywords)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Умението трябва да има име.", nameof(name));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Умението трябва да има описание.", nameof(description));

        Name = name;
        Description = description;
        _keywords = keywords.Select(k => k.ToLowerInvariant()).ToArray();
    }

    public string Name { get; }
    public string Description { get; }

    /// <summary>Колко пъти е използвано умението в тази сесия (само за четене отвън).</summary>
    public int UsageCount => _usageCount;

    public IReadOnlyList<string> Keywords => _keywords;

    /// <summary>ВИРТУАЛНО: по подразбиране 5. Наследниците МОГАТ да го сменят.</summary>
    public virtual int Priority => 5;

    /// <summary>
    /// ВИРТУАЛНО: по подразбиране търси ключови думи.
    /// Конверторите го презаписват (override), защото те търсят шаблон „число мярка в мярка“.
    /// </summary>
    public virtual bool CanHandle(string input) => TextHelper.ContainsKeyword(input, _keywords);

    /// <summary>
    /// „Шаблонен метод“ (Template Method): общите стъпки са тук и НЕ могат да се променят,
    /// а специфичната работа се делегира на абстрактния Handle().
    /// </summary>
    public SkillResult Execute(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new InvalidSkillInputException(Name, "Не мога да обработя празно съобщение.");

        _usageCount++;
        return Handle(input.Trim());
    }

    /// <summary>АБСТРАКТНО: всяко умение ЗАДЪЛЖИТЕЛНО казва как точно отговаря.</summary>
    protected abstract SkillResult Handle(string input);

    /// <summary>ВИРТУАЛНО: примери за менюто „помощ“. По подразбиране – първите ключови думи.</summary>
    public virtual IEnumerable<string> GetExamples() => _keywords.Take(2);

    public override string ToString() => $"{Name} – {Description}";
}
