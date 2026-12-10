namespace PluginBot.Models;

/// <summary>Въпрос от викторината. Неизменяем (immutable) обект с проверка в конструктора.</summary>
public class QuizQuestion
{
    private readonly string[] _options;

    public string Text { get; }
    public IReadOnlyList<string> Options => _options;
    public int CorrectIndex { get; }

    public QuizQuestion(string text, string[] options, int correctIndex)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Въпросът няма текст.", nameof(text));
        if (options is null || options.Length < 2)
            throw new ArgumentException("Нужни са поне 2 отговора.", nameof(options));
        if (correctIndex < 0 || correctIndex >= options.Length)
            throw new ArgumentOutOfRangeException(nameof(correctIndex), "Верният отговор е извън списъка.");

        Text = text;
        _options = (string[])options.Clone(); // копие – никой отвън не може да подмени отговорите
        CorrectIndex = correctIndex;
    }

    public string CorrectAnswer => _options[CorrectIndex];

    public bool IsCorrect(int answerIndex) => answerIndex == CorrectIndex;

    public override string ToString()
    {
        var lines = _options.Select((option, i) => $"   {i + 1}) {option}");
        return Text + Environment.NewLine + string.Join(Environment.NewLine, lines);
    }
}
