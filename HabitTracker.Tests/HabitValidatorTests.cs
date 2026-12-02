using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.Tests;

public class HabitValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateName_Empty_ReturnsError(string? name)
    {
        Assert.Equal("Введите название привычки", HabitValidator.ValidateName(name));
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void ValidateName_LengthBoundaries(int length, bool valid)
    {
        string name = new string('а', length);
        string? error = HabitValidator.ValidateName(name);
        Assert.Equal(valid, error is null);
    }

    [Fact]
    public void ValidateName_SurroundingSpacesNotCounted()
    {
        Assert.NotNull(HabitValidator.ValidateName("  аб  "));
    }

    [Theory]
    [InlineData("  Пить   воду ", "Пить воду")]
    [InlineData("Чтение", "Чтение")]
    [InlineData("   ", "")]
    [InlineData(null, "")]
    public void Normalize_CollapsesWhitespace(string? input, string expected)
    {
        Assert.Equal(expected, HabitValidator.Normalize(input));
    }

    [Fact]
    public void Validate_GoodRequest_NormalizesNameAndDescription()
    {
        var request = TestData.New(name: "  Пить   воду ", description: "  2 литра  ");

        var clean = HabitValidator.Validate(request);

        Assert.Equal("Пить воду", clean.Name);
        Assert.Equal("2 литра", clean.Description);
    }

    [Fact]
    public void Validate_BadName_ThrowsWithFieldError()
    {
        var ex = Assert.Throws<HabitException>(() => HabitValidator.Validate(TestData.New(name: "ab")));

        Assert.Equal(HabitErrorKind.ValidationFailed, ex.Kind);
        Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.Name)));
    }

    [Fact]
    public void Validate_Description200_Ok()
    {
        var request = TestData.New(description: new string('я', 200));
        var clean = HabitValidator.Validate(request);
        Assert.Equal(200, clean.Description.Length);
    }

    [Fact]
    public void Validate_Description201_Throws()
    {
        var request = TestData.New(description: new string('я', 201));

        var ex = Assert.Throws<HabitException>(() => HabitValidator.Validate(request));

        Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.Description)));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("")]
    public void Validate_UnknownIcon_Throws(string icon)
    {
        var ex = Assert.Throws<HabitException>(
            () => HabitValidator.Validate(TestData.New(icon: icon)));
        Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.IconKey)));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("")]
    public void Validate_UnknownColor_Throws(string color)
    {
        var ex = Assert.Throws<HabitException>(
            () => HabitValidator.Validate(TestData.New(color: color)));
        Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.ColorKey)));
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(14, true)]
    [InlineData(21, true)]
    [InlineData(30, true)]
    [InlineData(66, true)]
    [InlineData(100, true)]
    [InlineData(10, false)]
    [InlineData(0, false)]
    public void Validate_GoalMustBeFromList(int goal, bool valid)
    {
        if (valid)
        {
            var clean = HabitValidator.Validate(TestData.New(goal: goal));
            Assert.Equal(goal, clean.GoalDays);
        }
        else
        {
            var ex = Assert.Throws<HabitException>(
                () => HabitValidator.Validate(TestData.New(goal: goal)));
            Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.GoalDays)));
        }
    }
}