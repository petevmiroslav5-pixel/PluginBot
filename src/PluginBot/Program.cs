// ВРЕМЕННА версия на Program.cs (стъпка 7). В стъпка 11 логиката ще се премести в ChatBot.
using System.Text;
using PluginBot.Exceptions;
using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills;

Console.OutputEncoding = Encoding.UTF8;
try { Console.InputEncoding = Encoding.UTF8; } catch (IOException) { }

// Уменията се откриват САМИ – вече не ги изброяваме на ръка
var registry = new SkillRegistry();
registry.RegisterRange(SkillLoader.DiscoverSkills(typeof(Program).Assembly));
registry.Register(new HelpSkill(registry));

Console.WriteLine($"Заредени умения: {registry.Count}. Празен ред = край.");
while (true)
{
    Console.Write("Ти> ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
        break;

    // 1) умение, което води разговор (викторина); 2) иначе – кой може, по приоритет
    ISkill? skill = registry.Skills.FirstOrDefault(s => s is IInteractiveSkill { IsInConversation: true })
        ?? registry.Skills
            .Where(s => s.CanHandle(input))
            .OrderByDescending(s => s.Priority)
            .FirstOrDefault();

    if (skill is null)
    {
        Console.WriteLine("Бот> Не разбрах. Напиши „помощ“.");
        continue;
    }

    try
    {
        SkillResult result = skill.Execute(input);
        Console.WriteLine($"Бот [{skill.Name}]> {result.Message}");
    }
    catch (InvalidSkillInputException ex)
    {
        Console.WriteLine($"Бот [{skill.Name}]> {ex.Message}");
    }
}
