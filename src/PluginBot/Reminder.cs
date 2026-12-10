using System.Text.Json.Serialization;

namespace PluginBot.Models;

/// <summary>
/// Напомняне. Пример за капсулация: текстът се валидира, а IsDone може да се
/// промени САМО през метода MarkDone() – отвън не може да се „разсвърши“ напомняне.
/// </summary>
public class Reminder
{
    public const int MaxTextLength = 200;

    private string _text = "";

    public string Text
    {
        get => _text;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Напомнянето трябва да има текст.");
            if (value.Length > MaxTextLength)
                throw new ArgumentException($"Текстът е по-дълъг от {MaxTextLength} символа.");
            _text = value.Trim();
        }
    }

    public DateTime DueAt { get; }

    [JsonInclude]
    public bool IsDone { get; private set; }

    [JsonConstructor]
    public Reminder(string text, DateTime dueAt, bool isDone = false)
    {
        Text = text;          // минава през валидацията в set
        DueAt = dueAt;
        IsDone = isDone;
    }

    public bool IsDue(DateTime now) => !IsDone && now >= DueAt;

    public void MarkDone() => IsDone = true;

    public override string ToString() => $"{DueAt:dd.MM HH:mm:ss} – {Text}{(IsDone ? " (изпълнено)" : "")}";
}
