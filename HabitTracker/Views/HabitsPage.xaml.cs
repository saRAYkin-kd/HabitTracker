using HabitTracker.ViewModels;

namespace HabitTracker;

public partial class HabitsPage : ContentPage
{
    private readonly HabitsViewModel _viewModel;

    public HabitsPage(HabitsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Страница вкладки переиспользуется: обновляем при каждом показе.
    // Исключения обрабатываются внутри RefreshAsync.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.RefreshAsync();
    }
}