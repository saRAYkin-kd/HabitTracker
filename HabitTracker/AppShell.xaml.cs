using System.Diagnostics;
using HabitTracker.ViewModels;

namespace HabitTracker;

public partial class AppShell : Shell
{
    private bool _isConfirming;

    public AppShell()
    {
        InitializeComponent();

        // Страницы поверх вкладок
        Routing.RegisterRoute("add-habit", typeof(AddHabitPage));
        Routing.RegisterRoute("habit-details", typeof(HabitDetailsPage));

        // Подтверждение выхода с формы («Назад», жест, системная кнопка) — N13
        Navigating += OnShellNavigating;
    }

    private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (e.Source != ShellNavigationSource.Pop || CurrentPage is not AddHabitPage)
            return;

        // Диалог уже открыт: повторный «Назад» не должен уводить со страницы.
        if (_isConfirming)
        {
            e.Cancel();
            return;
        }

        if (CurrentPage.BindingContext is not AddHabitViewModel vm || !vm.HasUnsavedInput || vm.AllowLeave)
            return;

        // Приостанавливаем переход, пока пользователь не примет решение.
        var deferral = e.GetDeferral();
        _isConfirming = true;
        try
        {
            bool leave = await vm.ConfirmLeaveAsync();
            if (leave)
                vm.AllowLeave = true;   // чтобы не спросить второй раз
            else
                e.Cancel();
        }
        catch (Exception ex)
        {
            // Диалог или навигация дали сбой — остаёмся на форме без падения приложения.
            Debug.WriteLine($"[NAV] Подтверждение выхода: {ex}");
            e.Cancel();
        }
        finally
        {
            _isConfirming = false;
            deferral.Complete();
        }
    }

    // Журнал переходов для отчёта
    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        Debug.WriteLine($"[NAV] {args.Source}: {args.Previous?.Location} -> {args.Current?.Location}");
    }
}
