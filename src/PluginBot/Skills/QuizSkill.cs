using PluginBot.Exceptions;
using PluginBot.Helpers;
using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>
/// Викторина в няколко хода. Реализира ISkill, IPersistable (пази рекорда) и IInteractiveSkill
/// (докато тече играта, ботът праща всички отговори тук).
/// </summary>
public class QuizSkill : StatefulSkill<QuizStats>, IInteractiveSkill
{
    public const int QuestionsPerGame = 5;

    private static readonly QuizQuestion[] QuestionBank =
    {
        new("Кой принцип на ООП позволява един метод да се държи различно в различните класове?",
            new[] { "Капсулация", "Полиморфизъм", "Компилация", "Рекурсия" }, 1),
        new("Може ли да се създаде обект от абстрактен клас с new?",
            new[] { "Да, винаги", "Само ако е public", "Не", "Само в Main" }, 2),
        new("Колко интерфейса може да реализира един клас в C#?",
            new[] { "Само един", "Най-много два", "Колкото иска", "Нито един" }, 2),
        new("Коя ключова дума позволява метод да бъде презаписан в наследник?",
            new[] { "static", "virtual", "const", "readonly" }, 1),
        new("Какво прави ключовата дума override?",
            new[] { "Изтрива метода", "Презаписва виртуален/абстрактен метод", "Прави класа статичен", "Създава нов обект" }, 1),
        new("Кой модификатор скрива поле така, че да се вижда само в същия клас?",
            new[] { "public", "protected", "private", "internal" }, 2),
        new("Колко класа може да наследи директно един клас в C#?",
            new[] { "Един", "Два", "Неограничено", "Нула" }, 0),
        new("Какво означава буквата „I“ в имената ISkill и IPersistable?",
            new[] { "Integer", "Interface", "Internal", "Instance" }, 1),
        new("Кой метод на object често презаписваме, за да покажем обекта като текст?",
            new[] { "Equals()", "GetType()", "ToString()", "Finalize()" }, 2),
        new("Какъв е резултатът от 7 / 2 в C#, ако и двете числа са int?",
            new[] { "3.5", "3", "4", "Грешка" }, 1),
        new("Коя колекция пази двойки „ключ → стойност“?",
            new[] { "List<T>", "Queue<T>", "Dictionary<TKey, TValue>", "Stack<T>" }, 2),
        new("С коя конструкция хващаме изключение?",
            new[] { "if/else", "try/catch", "switch/case", "for/foreach" }, 1),
    };

    private static readonly string[] LetterAnswers = { "а", "б", "в", "г" };
    private static readonly string[] LatinAnswers = { "a", "b", "c", "d" };

    private readonly Random _random;
    private List<QuizQuestion> _currentQuestions = new();
    private int _currentIndex;
    private int _score;

    public QuizSkill() : this(Random.Shared)
    {
    }

    public QuizSkill(Random random)
        : base("Викторина", $"Игра с {QuestionsPerGame} въпроса за програмиране (пази рекорда ти)",
               "викторина", "quiz", "игра")
    {
        _random = random;
    }

    public bool IsInConversation { get; private set; }

    public void CancelConversation() => IsInConversation = false;

    protected override SkillResult Handle(string input)
    {
        if (!IsInConversation)
            return StartGame();

        string answer = TextHelper.Normalize(input);
        if (answer is "стоп" or "stop" or "изход" or "край")
        {
            IsInConversation = false;
            return SkillResult.Ok($"Викторината е прекратена. Верни отговори: {_score}.");
        }

        int answerIndex = ParseAnswer(answer, _currentQuestions[_currentIndex]);
        return CheckAnswer(answerIndex);
    }

    private SkillResult StartGame()
    {
        _currentQuestions = QuestionBank.OrderBy(_ => _random.Next()).Take(QuestionsPerGame).ToList();
        _currentIndex = 0;
        _score = 0;
        IsInConversation = true;

        return SkillResult.Ok(
            $"Започваме викторина! Отговаряй с номер (1-4). Напиши „стоп“ за край.{Environment.NewLine}" +
            CurrentQuestionText());
    }

    private int ParseAnswer(string answer, QuizQuestion question)
    {
        if (int.TryParse(answer, out int number) && number >= 1 && number <= question.Options.Count)
            return number - 1;

        int letter = Array.IndexOf(LetterAnswers, answer);
        if (letter < 0) letter = Array.IndexOf(LatinAnswers, answer);
        if (letter >= 0 && letter < question.Options.Count)
            return letter;

        // Може и да е написал самия отговор
        for (int i = 0; i < question.Options.Count; i++)
        {
            if (TextHelper.Normalize(question.Options[i]) == answer)
                return i;
        }

        // Изключение → ботът го показва, а играта продължава със същия въпрос.
        throw new InvalidSkillInputException(Name, $"Отговори с число от 1 до {question.Options.Count} (или „стоп“).");
    }

    private SkillResult CheckAnswer(int answerIndex)
    {
        QuizQuestion question = _currentQuestions[_currentIndex];
        string feedback;
        if (question.IsCorrect(answerIndex))
        {
            _score++;
            feedback = "Вярно!";
        }
        else
        {
            feedback = $"Грешно. Верният отговор е: {question.CorrectAnswer}.";
        }

        _currentIndex++;
        if (_currentIndex < _currentQuestions.Count)
            return SkillResult.Ok(feedback + Environment.NewLine + CurrentQuestionText());

        // Край на играта
        IsInConversation = false;
        bool isRecord = _score > State.BestScore;
        State.RecordGame(_score, _currentQuestions.Count);

        string verdict = _score switch
        {
            QuestionsPerGame => "Перфектно! Ти си ООП магьосник!",
            >= 3 => "Много добре!",
            _ => "Има още какво да се учи – опитай пак!"
        };

        return SkillResult.Ok(
            $"{feedback}{Environment.NewLine}Край! Резултат: {_score}/{_currentQuestions.Count}. {verdict}" +
            (isRecord ? " НОВ РЕКОРД!" : "") +
            $"{Environment.NewLine}Обща статистика – {State}");
    }

    private string CurrentQuestionText() =>
        $"Въпрос {_currentIndex + 1}/{_currentQuestions.Count}: {_currentQuestions[_currentIndex]}";

    /// <summary>Достъп само за четене до статистиката (за тестове).</summary>
    public QuizStats Stats => State;

    public override IEnumerable<string> GetExamples() => new[] { "викторина", "quiz" };
}
