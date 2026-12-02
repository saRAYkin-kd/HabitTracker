using HabitTracker.Data;
using HabitTracker.Services;
using HabitTracker.ViewModels;
using Microsoft.Extensions.Logging;

namespace HabitTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Службы Core: один экземпляр на всё приложение
        builder.Services.AddSingleton<IClock, SystemClock>();
        builder.Services.AddSingleton<IHabitRepository, SqliteHabitRepository>();
        builder.Services.AddSingleton<IHabitService, HabitService>();

        // Службы приложения (платформа)
        builder.Services.AddSingleton<IDialogService, ShellDialogService>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
        builder.Services.AddSingleton<SettingsService>();

        // ViewModel главной вкладки — Singleton: строка состояния N01
        // должна пережить переход на форму и обратно
        builder.Services.AddSingleton<HabitsViewModel>();

        builder.Services.AddTransient<StatisticsViewModel>();
        builder.Services.AddTransient<AddHabitViewModel>();
        builder.Services.AddTransient<HabitDetailsViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        builder.Services.AddTransient<HabitsPage>();
        builder.Services.AddTransient<StatisticsPage>();
        builder.Services.AddTransient<AddHabitPage>();
        builder.Services.AddTransient<HabitDetailsPage>();
        builder.Services.AddTransient<SettingsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}