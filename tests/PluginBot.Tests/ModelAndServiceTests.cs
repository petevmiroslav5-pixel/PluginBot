using PluginBot.Exceptions;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills;
using Xunit;

namespace PluginBot.Tests;

public class ModelAndServiceTests
{
    [Fact]
    public void Reminder_EmptyText_IsRejected()
    {
        Assert.Throws<ArgumentException>(() => new Reminder("   ", DateTime.Now));
    }

    [Fact]
    public void QuizQuestion_CorrectIndexOutOfRange_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuizQuestion("?", new[] { "а", "б" }, 5));
    }

    [Fact]
    public void QuizStats_RecordGame_UpdatesBestScore()
    {
        var stats = new QuizStats();
        stats.RecordGame(3, 5);
        stats.RecordGame(5, 5);
        stats.RecordGame(1, 5);

        Assert.Equal(3, stats.GamesPlayed);
        Assert.Equal(5, stats.BestScore);
        Assert.Throws<ArgumentException>(() => stats.RecordGame(6, 5));
    }

    [Fact]
    public void Quiz_FullGame_IsRecordedInStats()
    {
        var quiz = new QuizSkill(new Random(42));
        quiz.Execute("викторина");
        Assert.True(quiz.IsInConversation);

        for (int i = 0; i < QuizSkill.QuestionsPerGame; i++)
            quiz.Execute("1");

        Assert.False(quiz.IsInConversation);
        Assert.Equal(1, quiz.Stats.GamesPlayed);
    }

    [Fact]
    public void Registry_DuplicateName_Throws()
    {
        var registry = new SkillRegistry();
        registry.Register(new JokeSkill());

        Assert.Throws<DuplicateSkillException>(() => registry.Register(new JokeSkill()));
    }

    [Fact]
    public void SkillLoader_FindsAllConcreteSkillsWithParameterlessConstructor()
    {
        var skills = SkillLoader.DiscoverSkills(typeof(SkillLoader).Assembly);

        Assert.Equal(9, skills.Count);                                   // всички без HelpSkill
        Assert.DoesNotContain(skills, s => s is HelpSkill);
        Assert.Contains(skills, s => s is CoinFlipSkill);                // и „външния“ плъгин
    }

    [Fact]
    public void Storage_SaveAndLoad_RoundTrip()
    {
        string path = Path.Combine(Path.GetTempPath(), $"pluginbot-{Guid.NewGuid()}.json");
        var storage = new StorageService(path);
        var data = new BotData();
        data.History.Add(new ChatMessage(MessageAuthor.User, "здравей"));
        data.SkillStates["Test"] = "{}";

        storage.Save(data);
        BotData loaded = storage.Load();

        Assert.Single(loaded.History);
        Assert.Equal("здравей", loaded.History[0].Text);
        Assert.Equal(MessageAuthor.User, loaded.History[0].Author);
        File.Delete(path);
    }

    [Fact]
    public void Storage_CorruptedFile_ThrowsStorageException()
    {
        string path = Path.Combine(Path.GetTempPath(), $"pluginbot-{Guid.NewGuid()}.json");
        File.WriteAllText(path, "{ счупен json");

        Assert.Throws<StorageException>(() => new StorageService(path).Load());
        File.Delete(path);
    }

    [Fact]
    public void Statistics_TopSkillsAndUnansweredQuestions()
    {
        var history = new List<ChatMessage>
        {
            new(MessageAuthor.User, "виц"),
            new(MessageAuthor.Bot, "...", "Шеги"),
            new(MessageAuthor.User, "още виц"),
            new(MessageAuthor.Bot, "...", "Шеги"),
            new(MessageAuthor.User, "как се прави баница"),
            new(MessageAuthor.Bot, "Не разбрах"),
        };
        var stats = new StatisticsService();

        var top = stats.GetTopSkills(history);
        var unanswered = stats.GetUnansweredQuestions(history);

        Assert.Equal(new SkillUsage("Шеги", 2), top[0]);
        Assert.Equal(new[] { "как се прави баница" }, unanswered);
    }
}
