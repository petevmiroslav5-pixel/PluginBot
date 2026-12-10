using System.Text.Json.Serialization;

namespace PluginBot.Models;

public enum MessageAuthor
{
    User,
    Bot
}

/// <summary>
/// Едно съобщение от историята на разговора.
/// Всички свойства са само за четене – веднъж изпратено, съобщението не се променя.
/// </summary>
public class ChatMessage
{
    public const int MaxLength = 1000;

    public MessageAuthor Author { get; }
    public string Text { get; }
    public DateTime Timestamp { get; }

    /// <summary>Кое умение е отговорило (null = никое не е разбрало въпроса).</summary>
    public string? SkillName { get; }

    public ChatMessage(MessageAuthor author, string text, string? skillName = null)
        : this(author, text, DateTime.Now, skillName)
    {
    }

    // Този конструктор се използва и от System.Text.Json при зареждане от файл.
    [JsonConstructor]
    public ChatMessage(MessageAuthor author, string text, DateTime timestamp, string? skillName)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Съобщението не може да е празно.", nameof(text));

        Author = author;
        Text = text.Length > MaxLength ? text[..MaxLength] : text;
        Timestamp = timestamp;
        SkillName = skillName;
    }

    [JsonIgnore]
    public bool IsFromUser => Author == MessageAuthor.User;

    public override string ToString()
    {
        string who = IsFromUser ? "Ти" : "Бот";
        string skill = SkillName is null ? "" : $" ({SkillName})";
        return $"[{Timestamp:dd.MM HH:mm}] {who}{skill}: {Text}";
    }
}
