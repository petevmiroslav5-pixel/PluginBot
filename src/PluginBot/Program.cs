// ВРЕМЕННА версия на Program.cs (стъпка 11). В стъпка 13 ще я заменим с окончателната.
using System.Text;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills;

Console.OutputEncoding = Encoding.UTF8;
try { Console.InputEncoding = Encoding.UTF8; } catch (IOException) { }

var registry = new SkillRegistry();
registry.RegisterRange(SkillLoader.DiscoverSkills(typeof(Program).Assembly));
registry.Register(new HelpSkill(registry));

// Цялата логика „кой отговаря“ вече е в ChatBot
var bot = new ChatBot("Плъги", registry);

Console.WriteLine($"Заредени умения: {bot.Skills.Count}. Празен ред = край.");
while (true)
{
    Console.Write("Ти> ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
        break;

    BotReply reply = bot.Process(input);
    string skill = reply.SkillName is null ? "" : $" [{reply.SkillName}]";
    Console.WriteLine($"{bot.Name}{skill}> {reply.Text}");
}

Console.WriteLine($"В историята има {bot.History.Count} съобщения.");
