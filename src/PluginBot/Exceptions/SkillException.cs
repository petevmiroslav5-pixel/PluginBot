namespace PluginBot.Exceptions;

/// <summary>
/// Базово СОБСТВЕНО изключение за всички проблеми с умения.
/// Наследява Exception и добавя информация КОЕ умение е виновно.
/// </summary>
public class SkillException : Exception
{
    public string? SkillName { get; }

    public SkillException(string message, string? skillName = null, Exception? innerException = null)
        : base(message, innerException)
    {
        SkillName = skillName;
    }
}
