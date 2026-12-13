namespace PluginBot.Interfaces;

/// <summary>
/// Способност „следя времето и мога сам да кажа нещо“.
/// Конзолата пита периодично всички такива умения: „Имате ли нещо за казване сега?“
/// </summary>
public interface ITimedSkill
{
    /// <summary>Връща съобщенията, чието време е дошло (може да е празно).</summary>
    IEnumerable<string> CheckDue(DateTime now);
}
