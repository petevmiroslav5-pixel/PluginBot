using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills;
using Xunit;

namespace PluginBot.Tests;

public class ChatBotTests
{
    private static ChatBot CreateBot()
    {
        var registry = new SkillRegistry();
        registry.RegisterRange(SkillLoader.DiscoverSkills(typeof(ChatBot).Assembly));
        registry.Register(new HelpSkill(registry));
        return new ChatBot("Тест", registry);
    }

    [Theory]
    [InlineData("разкажи виц", "Шеги")]
    [InlineData("колко са 20 долара в лева", "Валути")]
    [InlineData("здравей, разкажи виц", "Шеги")]                       // поздравът е с най-нисък приоритет
    [InlineData("напомни ми след 2 часа да уча", "Напомняния")]        // не „Час и дата“, макар да има „час“
    [InlineData("какво е времето днес", "Времето")]
    [InlineData("хвърли зар", "Монета и зар")]
    public void Process_RoutesToCorrectSkill(string input, string expectedSkill)
    {
        BotReply reply = CreateBot().Process(input);

        Assert.Equal(expectedSkill, reply.SkillName);
    }

    [Fact]
    public void Process_UnknownQuestion_HasNoSkillAndIsSavedInHistory()
    {
        ChatBot bot = CreateBot();

        BotReply reply = bot.Process("как се прави баница");

        Assert.Null(reply.SkillName);
        Assert.False(reply.IsSuccess);
        Assert.Equal(2, bot.History.Count);
    }

    [Fact]
    public void Process_DuringQuiz_NumbersGoToQuiz()
    {
        ChatBot bot = CreateBot();
        bot.Process("викторина");

        BotReply reply = bot.Process("2");   // само „2“ – никое друго умение не би го разбрало

        Assert.Equal("Викторина", reply.SkillName);
    }

    [Fact]
    public void Process_BrokenSkill_DoesNotCrashTheBot()
    {
        var registry = new SkillRegistry();
        registry.Register(new BrokenSkill());
        var bot = new ChatBot("Тест", registry);

        BotReply reply = bot.Process("счупи се");

        Assert.False(reply.IsSuccess);
        Assert.Contains("се обърка", reply.Text);
    }

    [Fact]
    public void SnapshotAndRestore_KeepsHistoryAndSkillState()
    {
        ChatBot original = CreateBot();
        original.Process("напомни ми след 10 минути да пия вода");
        BotData data = original.CreateSnapshot();

        ChatBot restored = CreateBot();
        restored.Restore(data);

        Assert.Equal(original.History.Count, restored.History.Count);
        Assert.Contains("пия вода", restored.Process("покажи напомнянията").Text);
    }

    /// <summary>Умение, което винаги гърми – за да проверим, че ботът оцелява.</summary>
    private class BrokenSkill : ISkill
    {
        public string Name => "Счупено";
        public string Description => "Винаги хвърля изключение";
        public int Priority => 1;
        public bool CanHandle(string input) => true;
        public SkillResult Execute(string input) => throw new InvalidOperationException("бум");
    }
}
