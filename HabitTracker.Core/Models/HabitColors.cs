namespace HabitTracker.Models;

public static class HabitColors
{
    public const string Default = "blue";

    public static readonly IReadOnlyList<(string Key, string Hex, string Title)> All = new[]
    {
        ("blue",   "#2B6CB0", "Синий"),
        ("green",  "#2F7D4F", "Зелёный"),
        ("orange", "#B76E2E", "Оранжевый"),
        ("red",    "#B4493F", "Красный"),
        ("purple", "#6B5B9B", "Фиолетовый"),
        ("teal",   "#2C7A7B", "Бирюзовый"),
        ("pink",   "#B05A7A", "Розовый"),
        ("gray",   "#57606A", "Серый"),
    };

    public static string GetHex(string? key)
    {
        foreach (var item in All)
            if (item.Key == key)
                return item.Hex;

        return All.First(i => i.Key == Default).Hex;
    }

    public static IReadOnlyList<PickerOption> Options()
        => All.Select(i => new PickerOption(i.Key, i.Title)).ToList();
}