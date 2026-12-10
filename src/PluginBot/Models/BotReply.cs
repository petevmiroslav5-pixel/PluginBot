namespace PluginBot.Models;

/// <summary>Отговорът на бота към конзолата: текст, кое умение е отговорило и дали е успех.</summary>
public record BotReply(string Text, string? SkillName, bool IsSuccess);
