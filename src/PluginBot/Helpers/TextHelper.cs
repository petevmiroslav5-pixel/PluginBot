using System.Text;

namespace PluginBot.Helpers;

/// <summary>Помощни функции за обработка на текст (общи за всички умения).</summary>
public static class TextHelper
{
    /// <summary>Малки букви, без препинателни знаци, единични интервали.</summary>
    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "";

        var sb = new StringBuilder(input.Length);
        foreach (char c in input.ToLowerInvariant())
        {
            sb.Append(char.IsLetterOrDigit(c) || c == ':' ? c : ' ');
        }

        return string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public static string[] Words(string input) =>
        Normalize(input).Split(' ', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>
    /// Съдържа ли текстът някоя ключова дума?
    /// Фраза (с интервал) се търси като цяла; единична дума – като начало на дума
    /// („виц“ хваща и „вицове“, „време“ хваща и „времето“).
    /// </summary>
    public static bool ContainsKeyword(string input, IEnumerable<string> keywords)
    {
        string normalized = Normalize(input);
        string[] words = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return keywords.Any(keyword => keyword.Contains(' ')
            ? $" {normalized} ".Contains($" {keyword} ")
            : words.Any(w => w.StartsWith(keyword)));
    }

    /// <summary>Първа главна буква: „пловдив“ → „Пловдив“.</summary>
    public static string Capitalize(string text) =>
        string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text[1..];
}
