using System.Globalization;

namespace HabitTracker.Converters;

// true -> false: кнопка отметки недоступна, когда уже выполнено сегодня
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : true;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : false;
}