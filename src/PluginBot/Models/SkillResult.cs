namespace PluginBot.Models;

/// <summary>
/// Резултат от изпълнение на умение: текст + дали е успешен.
/// Конструкторът е private – обект се създава само през Ok() или Fail(),
/// така че е невъзможно да се получи резултат с празен текст (капсулация).
/// </summary>
public sealed class SkillResult
{
    public string Message { get; }
    public bool IsSuccess { get; }

    private SkillResult(string message, bool isSuccess)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Отговорът не може да е празен.", nameof(message));

        Message = message;
        IsSuccess = isSuccess;
    }

    public static SkillResult Ok(string message) => new(message, true);
    public static SkillResult Fail(string message) => new(message, false);

    public override string ToString() => IsSuccess ? Message : $"[!] {Message}";
}
