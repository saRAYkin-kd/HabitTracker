using HabitTracker.ViewModels;

namespace HabitTracker;

// Параметр маршрута "id" записывается в свойство HabitId
[QueryProperty(nameof(HabitId), "id")]
public partial class HabitDetailsPage : ContentPage
{
    private readonly HabitDetailsViewModel _viewModel;

    public HabitDetailsPage(HabitDetailsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Параметры приходят строками; сеттер не может быть async,
    // поэтому запускает защищённый метод загрузки
    public string HabitId
    {
        set
        {
            if (int.TryParse(value, out int id))
                _ = _viewModel.LoadAsync(id);
        }
    }
}