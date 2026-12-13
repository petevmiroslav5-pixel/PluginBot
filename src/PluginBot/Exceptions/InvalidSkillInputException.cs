namespace PluginBot.Exceptions;

/// <summary>
/// Потребителят е написал нещо, което умението не може да изпълни
/// (например „-500 C в F“ – под абсолютната нула).
/// Ботът хваща това изключение и показва съобщението вежливо, без програмата да спре.
/// </summary>
public class InvalidSkillInputException : SkillException
{
    public InvalidSkillInputException(string skillName, string message)
        : base(message, skillName)
    {
    }
}
