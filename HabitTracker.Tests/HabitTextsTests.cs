using HabitTracker.Logic;

namespace HabitTracker.Tests;

public class HabitTextsTests
{
    [Theory]
    [InlineData(0, "дней")]
    [InlineData(1, "день")]
    [InlineData(2, "дня")]
    [InlineData(4, "дня")]
    [InlineData(5, "дней")]
    [InlineData(11, "дней")]
    [InlineData(12, "дней")]
    [InlineData(14, "дней")]
    [InlineData(21, "день")]
    [InlineData(22, "дня")]
    [InlineData(25, "дней")]
    [InlineData(101, "день")]
    [InlineData(111, "дней")]
    public void DaysWord_RussianPluralRules(int n, string expected)
    {
        Assert.Equal(expected, HabitTexts.DaysWord(n));
    }

    [Fact]
    public void StreakText_FormatsWithWord()
    {
        Assert.Equal("Серия: 7 дней", HabitTexts.StreakText(7));
        Assert.Equal("Серия: 1 день", HabitTexts.StreakText(1));
    }

    [Fact]
    public void ProgressText_ShowsRealStreakEvenAboveGoal()
    {
        Assert.Equal("25 из 21 дн.", HabitTexts.ProgressText(25, 21));
    }

    [Fact]
    public void SummaryText_ShowsDoneOfTotal()
    {
        Assert.Equal("Сегодня выполнено: 2 из 5", HabitTexts.SummaryText(2, 5));
    }
}