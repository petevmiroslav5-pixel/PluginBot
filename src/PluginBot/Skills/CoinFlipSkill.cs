using PluginBot.Helpers;
using PluginBot.Interfaces;
using PluginBot.Models;

namespace PluginBot.Skills;

/// <summary>
/// „ВЪНШЕН“ плъгин – реализира директно интерфейса ISkill, БЕЗ да наследява BaseSkill.
///
/// Нарочно е направен така, за да се види разликата:
///  - интерфейсът е минималният договор – ботът го приема веднага;
///  - но всичко, което BaseSkill дава наготово (ключови думи, брояч, проверка за празен вход),
///    тук трябва да напишем сами.
/// Така изглежда плъгин, написан от друг човек, който не знае за нашия базов клас.
/// </summary>
public class CoinFlipSkill : ISkill
{
    private static readonly string[] CoinWords = { "монета", "ези", "тура", "coin", "flip" };
    private static readonly string[] DiceWords = { "зар", "dice", "roll" };

    private readonly Random _random;

    public CoinFlipSkill() : this(Random.Shared)
    {
    }

    public CoinFlipSkill(Random random)
    {
        _random = random;
    }

    public string Name => "Монета и зар";
    public string Description => "Хвърля монета (ези/тура) или зар (1-6) – за трудни решения";
    public int Priority => 5;

    public bool CanHandle(string input) =>
        TextHelper.ContainsKeyword(input, CoinWords.Concat(DiceWords));

    public SkillResult Execute(string input)
    {
        if (TextHelper.ContainsKeyword(input, DiceWords))
            return SkillResult.Ok($"Хвърлих зар... падна се {_random.Next(1, 7)}!");

        string side = _random.Next(2) == 0 ? "ЕЗИ" : "ТУРА";
        return SkillResult.Ok($"Хвърлих монета... {side}!");
    }

    public override string ToString() => $"{Name} – {Description}";
}
