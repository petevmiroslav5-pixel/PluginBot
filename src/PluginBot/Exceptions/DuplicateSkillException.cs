namespace PluginBot.Exceptions;

/// <summary>Опит да се регистрират две умения с едно и също име.</summary>
public class DuplicateSkillException : SkillException
{
    public DuplicateSkillException(string skillName)
        : base($"Вече има умение с име „{skillName}“.", skillName)
    {
    }
}
