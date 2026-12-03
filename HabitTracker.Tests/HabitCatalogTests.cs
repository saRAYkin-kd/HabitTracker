using HabitTracker.Models;

namespace HabitTracker.Tests;

public class HabitCatalogTests
{
    [Theory]
    [InlineData("water", "💧")]
    [InlineData("book", "📚")]
    public void GetGlyph_KnownKey_ReturnsGlyph(string key, string expected)
    {
        Assert.Equal(expected, HabitIcons.GetGlyph(key));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData(null)]
    public void GetGlyph_UnknownKey_ReturnsDefault(string? key)
    {
        Assert.Equal(HabitIcons.GetGlyph(HabitIcons.Default), HabitIcons.GetGlyph(key));
    }

    [Theory]
    [InlineData("blue", "#2B6CB0")]
    [InlineData("green", "#2F7D4F")]
    public void GetHex_KnownKey_ReturnsHex(string key, string expected)
    {
        Assert.Equal(expected, HabitColors.GetHex(key));
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData(null)]
    public void GetHex_UnknownKey_ReturnsDefault(string? key)
    {
        Assert.Equal(HabitColors.GetHex(HabitColors.Default), HabitColors.GetHex(key));
    }

    [Fact]
    public void Options_CountMatchesCatalog()
    {
        Assert.Equal(HabitIcons.All.Count, HabitIcons.Options().Count);
        Assert.Equal(HabitColors.All.Count, HabitColors.Options().Count);
    }
}