namespace PluginBot.Models;

/// <summary>
/// Всичко, което записваме във файла: историята + състоянието на уменията, които помнят.
/// Това е „кутия за пренос“ (DTO) – затова има публични get/set свойства (не полета!),
/// за да може System.Text.Json да я попълни.
/// </summary>
public class BotData
{
    public DateTime SavedAt { get; set; } = DateTime.Now;
    public List<ChatMessage> History { get; set; } = new();

    /// <summary>Ключ = IPersistable.StorageKey, стойност = JSON от SaveState().</summary>
    public Dictionary<string, string> SkillStates { get; set; } = new();
}
