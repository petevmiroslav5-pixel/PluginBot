using System.Reflection;
using PluginBot.Interfaces;

namespace PluginBot.Services;

/// <summary>
/// Намира АВТОМАТИЧНО всички класове, които реализират ISkill.
///
/// Това е „магията“ на принципа отворен/затворен: за ново умение пишеш само нов клас.
/// Не пипаш нито ChatBot, нито Program.cs – SkillLoader ще го открие сам при следващо стартиране.
///
/// Използва Reflection – програмата „разглежда собствения си код“ по време на работа.
/// </summary>
public static class SkillLoader
{
    public static IReadOnlyList<ISkill> DiscoverSkills(Assembly assembly)
    {
        return assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract)            // не може new на абстрактен клас
            .Where(type => typeof(ISkill).IsAssignableFrom(type))        // реализира ли ISkill?
            .Where(type => type.GetConstructor(Type.EmptyTypes) != null) // има ли конструктор без параметри?
            .OrderBy(type => type.Name)
            .Select(type => (ISkill)Activator.CreateInstance(type)!)     // new ...() по име на тип
            .ToList();
    }
}
