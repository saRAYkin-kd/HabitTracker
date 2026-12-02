using HabitTracker.Services;
using HabitTracker.ViewModels;

namespace HabitTracker;

public partial class App : Application
{
    private readonly HabitsViewModel _habitsViewModel;

    public App(SettingsService settings, HabitsViewModel habitsViewModel)
    {
        InitializeComponent();
        settings.ApplyTheme();

        _habitsViewModel = habitsViewModel;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());

        // Возврат из фона: «сегодня» могло измениться (в том числе после полуночи)
        window.Resumed += (_, _) => _habitsViewModel.RefreshToday();

        return window;
    }
}