using HabitTracker.Services;

namespace HabitTracker.ViewModels;

// Настройки: переключение светлой и тёмной темы.
public class SettingsViewModel : BaseViewModel
{
    private readonly SettingsService _settings;
    private bool _isDarkTheme;

    public SettingsViewModel(SettingsService settings)
    {
        _settings = settings;
        _isDarkTheme = settings.IsDarkTheme;
    }

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (!SetProperty(ref _isDarkTheme, value))
                return;

            _settings.Theme = value ? AppTheme.Dark : AppTheme.Light;

            OnPropertyChanged(nameof(ThemeName));
            OnPropertyChanged(nameof(ThemeDescription));
        }
    }

    public string ThemeName => IsDarkTheme ? "Тёмная" : "Светлая";

    public string ThemeDescription => IsDarkTheme
        ? "Приглушённые цвета для работы в тёмное время суток."
        : "Спокойные светлые цвета для работы днём.";

    public string VersionText => $"Версия {_settings.AppVersion}";

    // При показе страницы синхронизируем переключатель с фактической темой.
    public void RefreshFromSettings()
    {
        bool isDark = _settings.IsDarkTheme;
        if (SetProperty(ref _isDarkTheme, isDark, nameof(IsDarkTheme)))
        {
            OnPropertyChanged(nameof(ThemeName));
            OnPropertyChanged(nameof(ThemeDescription));
        }
    }
}
