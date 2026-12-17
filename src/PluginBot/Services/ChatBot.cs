using PluginBot.Exceptions;
using PluginBot.Interfaces;
using PluginBot.Models;

namespace PluginBot.Services;

/// <summary>
/// „Мозъкът“ на бота. Получава текст, избира кое умение да отговори и пази историята.
///
/// ВАЖНО: в този клас НЯМА нито едно споменаване на конкретно умение (JokeSkill, QuizSkill…).
/// Работи само с интерфейсите ISkill, IInteractiveSkill, IPersistable и ITimedSkill.
/// Затова никога не се налага да го променяме, когато добавяме нови умения.
/// </summary>
public class ChatBot
{
    private readonly SkillRegistry _registry;
    private readonly List<ChatMessage> _history = new();

    public ChatBot(string name, SkillRegistry registry)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ботът трябва да има име.", nameof(name));

        Name = name;
        _registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }

    public string Name { get; }

    public IReadOnlyList<ChatMessage> History => _history.AsReadOnly();

    public IReadOnlyList<ISkill> Skills => _registry.Skills;

    /// <summary>Обработва едно съобщение от потребителя.</summary>
    public BotReply Process(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return new BotReply("Напиши нещо :)", null, false);

        _history.Add(new ChatMessage(MessageAuthor.User, input));

        ISkill? skill = SelectSkill(input);
        SkillResult result;

        if (skill is null)
        {
            result = SkillResult.Fail("Не разбрах. Напиши „помощ“, за да видиш какво мога. " +
                                      "(Записах въпроса – може да стане идея за ново умение!)");
        }
        else
        {
            try
            {
                result = skill.Execute(input);   // ПОЛИМОРФИЗЪМ: не знаем кой клас точно ще отговори
            }
            catch (InvalidSkillInputException ex)
            {
                result = SkillResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                // Едно счупено умение не бива да срине целия бот.
                result = SkillResult.Fail($"Умението „{skill.Name}“ се обърка: {ex.Message}");
            }
        }

        _history.Add(new ChatMessage(MessageAuthor.Bot, result.Message, skill?.Name));
        return new BotReply(result.Message, skill?.Name, result.IsSuccess);
    }

    /// <summary>
    /// 1) Ако някое умение води разговор (викторина) – то получава съобщението.
    /// 2) Иначе: всички умения, които казват „мога“, подредени по приоритет – печели първото.
    /// </summary>
    public ISkill? SelectSkill(string input)
    {
        // Pattern matching: IInteractiveSkill { IsInConversation: true } и едновременно ISkill
        ISkill? active = _registry.Skills
            .FirstOrDefault(s => s is IInteractiveSkill { IsInConversation: true });
        if (active is not null)
            return active;

        return _registry.Skills
            .Where(s => s.CanHandle(input))
            .OrderByDescending(s => s.Priority)
            .FirstOrDefault();
    }

    /// <summary>За демонстрацията „/кой“: всяко умение казва дали може да отговори.</summary>
    public IEnumerable<(ISkill Skill, bool CanHandle)> AskAllSkills(string input) =>
        _registry.Skills
            .Select(s => (Skill: s, CanHandle: s.CanHandle(input)))
            .OrderByDescending(x => x.CanHandle)
            .ThenByDescending(x => x.Skill.Priority);

    /// <summary>Пита уменията, които следят времето, дали имат какво да кажат.</summary>
    public IReadOnlyList<string> CheckTimedSkills(DateTime now) =>
        _registry.GetSkillsOf<ITimedSkill>()
            .SelectMany(s => s.CheckDue(now))
            .ToList();

    /// <summary>Събира всичко за запис във файл.</summary>
    public BotData CreateSnapshot() => new()
    {
        SavedAt = DateTime.Now,
        History = _history.ToList(),
        SkillStates = _registry.GetSkillsOf<IPersistable>()
            .ToDictionary(p => p.StorageKey, p => p.SaveState())
    };

    /// <summary>Възстановява историята и паметта на уменията. Връща предупреждения (ако има).</summary>
    public IReadOnlyList<string> Restore(BotData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var warnings = new List<string>();

        _history.Clear();
        _history.AddRange(data.History);

        foreach (IPersistable persistable in _registry.GetSkillsOf<IPersistable>())
        {
            if (!data.SkillStates.TryGetValue(persistable.StorageKey, out string? json))
                continue;

            try
            {
                persistable.LoadState(json);
            }
            catch (StorageException ex)
            {
                warnings.Add(ex.Message);   // едно повредено умение не спира зареждането на другите
            }
        }

        return warnings;
    }
}
