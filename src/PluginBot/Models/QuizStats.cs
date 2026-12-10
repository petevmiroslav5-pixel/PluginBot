using System.Text.Json.Serialization;

namespace PluginBot.Models;

/// <summary>Статистика на викторината, която се запазва между стартиранията.</summary>
public class QuizStats
{
    [JsonInclude] public int GamesPlayed { get; private set; }
    [JsonInclude] public int BestScore { get; private set; }
    [JsonInclude] public int TotalCorrect { get; private set; }
    [JsonInclude] public int TotalAsked { get; private set; }

    /// <summary>Единственият начин да се промени статистиката – с проверка на данните.</summary>
    public void RecordGame(int correct, int asked)
    {
        if (asked <= 0 || correct < 0 || correct > asked)
            throw new ArgumentException("Невалиден резултат от игра.");

        GamesPlayed++;
        TotalCorrect += correct;
        TotalAsked += asked;
        BestScore = Math.Max(BestScore, correct);
    }

    [JsonIgnore] // изчислява се, няма нужда да се записва
    public double SuccessRate => TotalAsked == 0 ? 0 : (double)TotalCorrect / TotalAsked;

    public override string ToString() =>
        $"Игри: {GamesPlayed}, най-добър резултат: {BestScore}, успеваемост: {SuccessRate:P0}";
}
