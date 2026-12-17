using System.Text;
using PluginBot.Services;
using PluginBot.Skills;
using PluginBot.UI;

// Кирилица в конзолата (особено важно под Windows)
Console.OutputEncoding = Encoding.UTF8;
try { Console.InputEncoding = Encoding.UTF8; } catch (IOException) { /* някои конзоли не позволяват */ }

// 1) Регистър + автоматично откриване на всички умения (без да ги изброяваме!)
var registry = new SkillRegistry();
registry.RegisterRange(SkillLoader.DiscoverSkills(typeof(Program).Assembly));

// 2) HelpSkill има нужда от регистъра, затова го добавяме ръчно
registry.Register(new HelpSkill(registry));

// 3) Ботът, файлът с данни и конзолата
var bot = new ChatBot("Плъги", registry);
var storage = new StorageService(Path.Combine(AppContext.BaseDirectory, "data", "bot-data.json"));
string samplePath = Path.Combine(AppContext.BaseDirectory, "SampleData", "sample-data.json");

new ConsoleUI(bot, storage, new StatisticsService(), samplePath).Run();
