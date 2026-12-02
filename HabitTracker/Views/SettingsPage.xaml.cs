using HabitTracker.ViewModels;

namespace HabitTracker;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel;

    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Тема могла быть изменена системой, пока страница была скрыта.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RefreshFromSettings();
    }
}
