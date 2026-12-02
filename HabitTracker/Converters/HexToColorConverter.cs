using System.Globalization;
using HabitTracker.Models;

namespace HabitTracker.Converters;

// hex -> Color выполняется в приложении, а не в Core
public class HexToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string hex = value as string ?? HabitColors.GetHex(HabitColors.Default);
        try
        {
            return Color.FromArgb(hex);
        }
        catch
        {
            return Color.FromArgb(HabitColors.GetHex(HabitColors.Default));
        }
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}