namespace PluginBot.Interfaces;

/// <summary>
/// Способност „мога да запазвам и зареждам състоянието си“.
/// Реализира се само от уменията, които ИМАТ какво да помнят (напомняния, резултати от викторина).
/// Затова е отделен интерфейс, а не част от ISkill – шегите нямат нужда от памет.
/// </summary>
public interface IPersistable
{
    /// <summary>Ключ, под който състоянието се пази във файла.</summary>
    string StorageKey { get; }

    /// <summary>Връща състоянието като JSON текст.</summary>
    string SaveState();

    /// <summary>Възстановява състоянието от JSON текст.</summary>
    void LoadState(string json);
}
