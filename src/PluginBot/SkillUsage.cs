namespace PluginBot.Models;

/// <summary>Колко пъти е използвано дадено умение (резултат от LINQ заявка).</summary>
public record SkillUsage(string SkillName, int Count);
