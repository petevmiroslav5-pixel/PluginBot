using PluginBot.Models;

namespace PluginBot.Interfaces;

/// <summary>
/// ДОГОВОРЪТ на всяко умение (плъгин).
/// Ботът познава САМО този интерфейс – не знае нищо за шеги, валути или викторини.
/// Благодарение на това можем да добавяме нови умения, без да пипаме кода на бота
/// (принцип „отворен за разширение, затворен за промяна“).
/// </summary>
public interface ISkill
{
    /// <summary>Уникално име, например „Шеги“.</summary>
    string Name { get; }

    /// <summary>Кратко описание за менюто „помощ“.</summary>
    string Description { get; }

    /// <summary>Колкото по-голям, толкова по-рано умението получава шанс да отговори.</summary>
    int Priority { get; }

    /// <summary>„Мога ли да отговоря на това съобщение?“ – всяко умение решава само.</summary>
    bool CanHandle(string input);

    /// <summary>Изпълнява умението и връща отговор.</summary>
    SkillResult Execute(string input);
}
