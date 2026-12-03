namespace HabitTracker.Models;

public static class HabitIcons
{
    public const string Default = "book";

    public static readonly IReadOnlyList<(string Key, string Glyph, string Title)> All = new[]
    {
        ("water", "💧", "Вода"),
        ("run",   "🏃", "Бег"),
        ("book",  "📚", "Чтение"),
        ("yoga",  "🧘", "Медитация"),
        ("sleep", "💤", "Сон"),
        ("food",  "🥗", "Питание"),
        ("write", "✍️", "Письмо"),
        ("music", "🎸", "Музыка"),
    };

    // Неизвестный ключ -> значение по умолчанию (устойчивость к испорченным данным)
    public static string GetGlyph(string? key)
    {
        foreach (var item in All)
            if (item.Key == key)
                return item.Glyph;

        return All.First(i => i.Key == Default).Glyph;
    }

    public static IReadOnlyList<PickerOption> Options()
        => All.Select(i => new PickerOption(i.Key, $"{i.Glyph} {i.Title}")).ToList();
}