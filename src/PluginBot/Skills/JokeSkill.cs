using PluginBot.Models;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>Разказва вицове, без да повтаря, докато не изчерпа всички.</summary>
public class JokeSkill : BaseSkill
{
    private static readonly string[] Jokes =
    {
        "Защо програмистите бъркат Хелоуин и Коледа? Защото OCT 31 == DEC 25.",
        "Има 10 вида хора – тези, които разбират двоичната система, и тези, които не я разбират.",
        "Програмист отива до магазина. Жена му: „Вземи хляб, а ако има яйца – вземи 6.“ Връща се с 6 хляба.",
        "– Колко програмисти трябват, за да сменят крушка? – Нито един, това е хардуерен проблем.",
        "Абстрактният клас отишъл на купон, но никой не успял да го инстанцира.",
        "Обичам полиморфизма – един метод, а всеки път различна изненада!",
        "Моят код работи и не знам защо. Вчера не работеше и също не знаех защо.",
        "Наследяването е най-лесният начин да получиш методи, без да си ги писал.",
        "„Работи на моя компютър“ – най-честото оправдание след „кучето изяде домашното“.",
    };

    private readonly Random _random;
    private readonly Queue<string> _queue = new();

    public JokeSkill() : this(Random.Shared)
    {
    }

    public JokeSkill(Random random)
        : base("Шеги", "Разказва програмистки вицове", "виц", "шега", "шеги", "смешн", "разсмей", "joke")
    {
        _random = random;
    }

    protected override SkillResult Handle(string input)
    {
        if (_queue.Count == 0)
        {
            // Разбъркваме всички вицове наново (LINQ: OrderBy по случайно число)
            foreach (string joke in Jokes.OrderBy(_ => _random.Next()))
                _queue.Enqueue(joke);
        }

        return SkillResult.Ok(_queue.Dequeue());
    }

    public override IEnumerable<string> GetExamples() => new[] { "разкажи виц", "joke" };
}
