using PluginBot.Exceptions;
using PluginBot.Skills;
using Xunit;

namespace PluginBot.Tests;

public class ConverterSkillTests
{
    [Fact]
    public void Currency_ConvertsLevaToEuro()
    {
        var skill = new CurrencyConverterSkill();

        var result = skill.Execute("колко са 195.583 лева в евро");

        Assert.True(result.IsSuccess);
        Assert.Contains("100", result.Message);
        Assert.Contains("EUR", result.Message);
    }

    [Theory]
    [InlineData("100 лева в евро", true)]
    [InlineData("50 usd to eur", true)]
    [InlineData("100 c в f", false)]              // това е температура
    [InlineData("след 10 часа в офиса", false)]   // няма валути
    [InlineData("разкажи виц", false)]
    public void Currency_CanHandle_DecidesByItself(string input, bool expected)
    {
        Assert.Equal(expected, new CurrencyConverterSkill().CanHandle(input));
    }

    [Fact]
    public void Temperature_BoilingWaterIs212Fahrenheit()
    {
        var result = new TemperatureConverterSkill().Execute("100 c в f");

        Assert.Contains("212", result.Message);
    }

    [Fact]
    public void Temperature_BelowAbsoluteZero_ThrowsCustomException()
    {
        var skill = new TemperatureConverterSkill();

        var ex = Assert.Throws<InvalidSkillInputException>(() => skill.Execute("-500 c в k"));
        Assert.Equal("Температура", ex.SkillName);
    }
}
