using PluginBot.Helpers;
using PluginBot.Exceptions;
using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills.Base;

namespace PluginBot.UI;

/// <summary>
/// Всичко, свързано с конзолата: цветове, команди, четене на вход.
/// Ботът (ChatBot) не знае нищо за конзолата – така утре можем да сложим прозорец (WPF)
/// или уеб страница, без да пипаме логиката.
/// </summary>
public class ConsoleUI
{
    private readonly ChatBot _bot;
    private readonly StorageService _storage;
    private readonly StatisticsService _statistics;
    private readonly string? _sampleDataPath;
    private readonly object _consoleLock = new();

    public ConsoleUI(ChatBot bot, StorageService storage, StatisticsService statistics, string? sampleDataPath = null)
    {
        _bot = bot ?? throw new ArgumentNullException(nameof(bot));
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _statistics = statistics ?? throw new ArgumentNullException(nameof(statistics));
        _sampleDataPath = sampleDataPath;
    }

    public void Run()
    {
        PrintBanner();
        LoadData();

        // Всяка секунда питаме уменията, които следят времето (напомнянията).
        using var timer = new Timer(_ => ShowTimedMessages(), null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));

        while (true)
        {
            Write("Ти> ", ConsoleColor.Yellow);
            string? input = Console.ReadLine();
            if (input is null)          // край на входа (Ctrl+Z / пренасочен файл)
                break;

            input = input.Trim();
            if (input.Length == 0)
                continue;

            if (input.StartsWith('/'))
            {
                if (!HandleCommand(input))
                    break;
                continue;
            }

            PrintReply(_bot.Process(input));
        }

        SaveData();
        WriteLine("Довиждане! Данните са запазени.", ConsoleColor.Cyan);
    }

    // ---------------------------------------------------------------- команди

    /// <returns>false, ако потребителят иска изход.</returns>
    private bool HandleCommand(string input)
    {
        string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string command = parts[0].ToLowerInvariant();
        string argument = parts.Length > 1 ? parts[1].Trim() : "";

        switch (command)
        {
            case "/изход" or "/exit" or "/quit":
                return false;
            case "/умения" or "/skills":
                ShowSkills();
                break;
            case "/кой" or "/who":
                ShowWhoCanHandle(argument);
                break;
            case "/статистика" or "/stats":
                ShowStatistics();
                break;
            case "/история" or "/history":
                ShowHistory(argument);
                break;
            case "/запази" or "/save":
                SaveData();
                break;
            case "/изчисти" or "/cls":
                Console.Clear();
                PrintBanner();
                break;
            case "/помощ" or "/help" or "/?":
                PrintCommands();
                break;
            default:
                WriteLine($"Непозната команда {command}. Напиши /помощ.", ConsoleColor.Red);
                break;
        }
        return true;
    }

    private void PrintCommands()
    {
        WriteLine("Команди:", ConsoleColor.Cyan);
        WriteLine("  /умения          – всички умения, техните класове и интерфейси");
        WriteLine("  /кой <текст>     – ДЕМО: питам всяко умение дали може да отговори");
        WriteLine("  /статистика      – най-използвани умения, въпроси без отговор");
        WriteLine("  /история [дума]  – последните съобщения или търсене");
        WriteLine("  /запази          – записва данните във файл");
        WriteLine("  /изчисти         – изчиства екрана");
        WriteLine("  /изход           – запазва и затваря");
        WriteLine("Всичко без „/“ отива при бота. Опитай: „помощ“.", ConsoleColor.DarkGray);
    }

    /// <summary>
    /// ПОЛИМОРФИЗЪМ + PATTERN MATCHING: обхождаме List&lt;ISkill&gt; и всеки обект
    /// се описва сам (ToString), а switch по тип решава цвета и етикета.
    /// </summary>
    private void ShowSkills()
    {
        WriteLine($"Заредени умения ({_bot.Skills.Count}):", ConsoleColor.Cyan);

        foreach (ISkill skill in _bot.Skills.OrderByDescending(s => s.Priority).ThenBy(s => s.Name))
        {
            (string label, ConsoleColor color) = Describe(skill);
            WriteLine($"  [{label}] {skill}", color);

            string chain = string.Join(" → ", GetInheritanceChain(skill.GetType()));
            string interfaces = string.Join(", ", skill.GetType().GetInterfaces().Select(TypeNames.Friendly));
            string usage = skill is BaseSkill baseSkill ? $"{baseSkill.UsageCount} пъти" : "не се брои (не наследява BaseSkill)";

            WriteLine($"      клас: {chain}", ConsoleColor.DarkGray);
            WriteLine($"      интерфейси: {interfaces}", ConsoleColor.DarkGray);
            WriteLine($"      приоритет: {skill.Priority}, използвано: {usage}", ConsoleColor.DarkGray);
        }
    }

    /// <summary>Switch по ТИП (pattern matching). Редът е важен – първото съвпадение печели.</summary>
    private static (string Label, ConsoleColor Color) Describe(ISkill skill) => skill switch
    {
        ConverterSkill => ("конвертор", ConsoleColor.Cyan),
        IInteractiveSkill => ("игра", ConsoleColor.Magenta),
        IPersistable => ("с памет", ConsoleColor.Yellow),
        BaseSkill => ("стандартно", ConsoleColor.Green),
        _ => ("външен плъгин", ConsoleColor.Gray)
    };

    private static IEnumerable<string> GetInheritanceChain(Type type)
    {
        for (Type? current = type; current is not null && current != typeof(object); current = current.BaseType)
            yield return TypeNames.Friendly(current);
    }

    /// <summary>„Аха“ моментът: един и същ въпрос, всяко умение отговаря различно.</summary>
    private void ShowWhoCanHandle(string text)
    {
        if (text.Length == 0)
        {
            WriteLine("Използване: /кой колко са 20 лева в евро", ConsoleColor.Red);
            return;
        }

        WriteLine($"Питам всички умения: „{text}“ – кой може да отговори?", ConsoleColor.Cyan);
        foreach ((ISkill skill, bool canHandle) in _bot.AskAllSkills(text))
        {
            if (canHandle)
                WriteLine($"   ДА  {skill.Name} (приоритет {skill.Priority})", ConsoleColor.Green);
            else
                WriteLine($"   не  {skill.Name}", ConsoleColor.DarkGray);
        }

        ISkill? winner = _bot.SelectSkill(text);
        WriteLine(winner is null
            ? "→ Никой не може. Ето идея за ново умение!"
            : $"→ Отговаря: {winner.Name}", ConsoleColor.Yellow);
    }

    private void ShowStatistics()
    {
        IReadOnlyList<ChatMessage> history = _bot.History;
        WriteLine("Статистика:", ConsoleColor.Cyan);
        WriteLine($"  Съобщения от теб: {_statistics.CountUserMessages(history)}");

        int? hour = _statistics.GetBusiestHour(history);
        if (hour is not null)
            WriteLine($"  Най-активен час: {hour}:00 – {hour + 1}:00");

        IReadOnlyList<SkillUsage> top = _statistics.GetTopSkills(history);
        if (top.Count > 0)
        {
            WriteLine("  Най-използвани умения:");
            int max = top.Max(u => u.Count);
            foreach (SkillUsage usage in top)
            {
                string bar = new('#', Math.Max(1, usage.Count * 20 / max));
                WriteLine($"    {usage.SkillName,-14} {bar} {usage.Count}", ConsoleColor.Green);
            }
        }

        IReadOnlyList<string> unanswered = _statistics.GetUnansweredQuestions(history);
        if (unanswered.Count > 0)
        {
            WriteLine("  Въпроси без отговор (идеи за нови умения):");
            foreach (string question in unanswered.Take(5))
                WriteLine($"    ? {question}", ConsoleColor.Magenta);
        }
    }

    private void ShowHistory(string term)
    {
        IEnumerable<ChatMessage> messages = term.Length == 0
            ? _bot.History.TakeLast(15)
            : _statistics.Search(_bot.History, term);

        List<ChatMessage> list = messages.ToList();
        WriteLine(term.Length == 0 ? "Последни съобщения:" : $"Намерени {list.Count} съобщения с „{term}“:", ConsoleColor.Cyan);
        foreach (ChatMessage message in list)
            WriteLine($"  {message}", message.IsFromUser ? ConsoleColor.Yellow : ConsoleColor.Gray);
    }

    // ---------------------------------------------------------------- данни

    private void LoadData()
    {
        try
        {
            BotData data;
            if (_storage.HasSavedData)
            {
                data = _storage.Load();
                WriteLine($"Заредих {data.History.Count} съобщения от предишния път ({data.SavedAt:dd.MM.yyyy HH:mm}).", ConsoleColor.DarkGray);
            }
            else if (_sampleDataPath is not null && File.Exists(_sampleDataPath))
            {
                data = _storage.LoadFrom(_sampleDataPath);
                WriteLine("Първо стартиране – заредих примерни данни.", ConsoleColor.DarkGray);
            }
            else
            {
                return;
            }

            foreach (string warning in _bot.Restore(data))
                WriteLine($"Внимание: {warning}", ConsoleColor.Red);
        }
        catch (StorageException ex)
        {
            WriteLine($"{ex.Message} Започвам на чисто.", ConsoleColor.Red);
        }
    }

    private void SaveData()
    {
        try
        {
            _storage.Save(_bot.CreateSnapshot());
            WriteLine($"Запазено в {_storage.FilePath}", ConsoleColor.DarkGray);
        }
        catch (StorageException ex)
        {
            WriteLine(ex.Message, ConsoleColor.Red);
        }
    }

    // ---------------------------------------------------------------- извеждане

    private void ShowTimedMessages()
    {
        IReadOnlyList<string> messages = _bot.CheckTimedSkills(DateTime.Now);
        if (messages.Count == 0)
            return;

        lock (_consoleLock)
        {
            Console.WriteLine();
            foreach (string message in messages)
                WriteLine($"  >>> {message} <<<", ConsoleColor.Magenta);
            Write("Ти> ", ConsoleColor.Yellow);
        }
    }

    private void PrintReply(BotReply reply)
    {
        string skill = reply.SkillName is null ? "" : $" [{reply.SkillName}]";
        lock (_consoleLock)
        {
            Write($"{_bot.Name}{skill}> ", ConsoleColor.Cyan);
            WriteLine(reply.Text, reply.IsSuccess ? ConsoleColor.White : ConsoleColor.DarkYellow);
        }
    }

    private void PrintBanner()
    {
        WriteLine("==============================================", ConsoleColor.Cyan);
        WriteLine($"   {_bot.Name} – AI асистент с разширения", ConsoleColor.Cyan);
        WriteLine($"   Заредени умения: {_bot.Skills.Count}. Напиши „помощ“ или /помощ", ConsoleColor.Cyan);
        WriteLine("==============================================", ConsoleColor.Cyan);
    }

    private void Write(string text, ConsoleColor color = ConsoleColor.Gray)
    {
        lock (_consoleLock)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }

    private void WriteLine(string text, ConsoleColor color = ConsoleColor.Gray) => Write(text + Environment.NewLine, color);
}
