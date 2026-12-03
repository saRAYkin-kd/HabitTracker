using HabitTracker.ViewModels;

namespace HabitTracker;

public partial class AddHabitPage : ContentPage
{
    public AddHabitPage(AddHabitViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}