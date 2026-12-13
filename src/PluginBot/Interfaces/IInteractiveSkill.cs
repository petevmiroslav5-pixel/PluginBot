namespace PluginBot.Interfaces;

/// <summary>
/// Способност „водя разговор в няколко стъпки“ (например викторина).
/// Докато IsInConversation е true, ботът праща ВСЯКО следващо съобщение на това умение,
/// дори да не съдържа ключова дума (отговорът „2“ не значи нищо за другите умения).
/// </summary>
public interface IInteractiveSkill
{
    bool IsInConversation { get; }

    /// <summary>Прекратява разговора принудително.</summary>
    void CancelConversation();
}
