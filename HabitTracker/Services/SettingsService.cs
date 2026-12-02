namespace HabitTracker.Services;

// Настройки приложения. Сейчас здесь только тема оформления.
public class SettingsService
{
    private const string ThemeKey = "theme_mode";

    public AppTheme Theme
    {
        get
        {
            int stored = Preferences.Default.Get(ThemeKey, (int)AppTheme.Unspecified);
            return Enum.IsDefined(typeof(AppTheme), stored)
                ? (AppTheme)stored
                : AppTheme.Unspecified;
        }
        set
        {
            Preferences.Default.Set(ThemeKey, (int)value);
            ApplyTheme();
        }
    }

    // Тема, которая реально показана пользователю:
    // если явный выбор не сделан, берём системную.
    public bool IsDarkTheme =>
        Theme == AppTheme.Dark
        || (Theme == AppTheme.Unspecified && Application.Current?.RequestedTheme == AppTheme.Dark);

    public string AppVersion => AppInfo.Current.VersionString;

    public void ApplyTheme()
    {
        if (Application.Current is { } app)
            app.UserAppTheme = Theme;
    }
}
