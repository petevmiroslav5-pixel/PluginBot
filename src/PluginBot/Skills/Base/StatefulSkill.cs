using System.Text.Encodings.Web;
using System.Text.Json;
using PluginBot.Exceptions;
using PluginBot.Interfaces;

namespace PluginBot.Skills.Base;

/// <summary>
/// Второ ниво: BaseSkill → StatefulSkill&lt;TState&gt; → ReminderSkill / QuizSkill.
///
/// Умение, което ПОМНИ нещо между стартиранията. Реализира IPersistable веднъж за всички:
/// състоянието е от тип TState (generic), а запис/четене в JSON става тук.
/// Наследниците просто работят със свойството State и не пишат нито ред код за JSON.
/// </summary>
/// <typeparam name="TState">Какво точно се помни, напр. List&lt;Reminder&gt; или QuizStats.</typeparam>
public abstract class StatefulSkill<TState> : BaseSkill, IPersistable
    where TState : class, new()
{
    // Кирилицата да остане четима във файла („пия вода“, а не „\u043F\u0438…“)
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    protected StatefulSkill(string name, string description, params string[] keywords)
        : base(name, description, keywords)
    {
    }

    /// <summary>Състоянието. Наследниците го четат и променят, отвън е невидимо.</summary>
    protected TState State { get; private set; } = new();

    public virtual string StorageKey => GetType().Name;

    public string SaveState() => JsonSerializer.Serialize(State, JsonOptions);

    public void LoadState(string json)
    {
        try
        {
            State = JsonSerializer.Deserialize<TState>(json, JsonOptions) ?? new TState();
            OnStateLoaded();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new StorageException($"Запазените данни на „{Name}“ са повредени и бяха пропуснати.", ex);
        }
    }

    /// <summary>ВИРТУАЛНО: „кука“, която наследниците могат да използват след зареждане.</summary>
    protected virtual void OnStateLoaded()
    {
    }
}
