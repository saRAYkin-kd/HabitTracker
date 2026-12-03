namespace HabitTracker.Behaviors;

// Базовый класс поведения с пробросом BindingContext страницы
public class BehaviorBase<T> : Behavior<T> where T : BindableObject
{
    protected T? AssociatedObject { get; private set; }

    protected override void OnAttachedTo(T bindable)
    {
        base.OnAttachedTo(bindable);
        AssociatedObject = bindable;
        BindingContext = bindable.BindingContext;
        bindable.BindingContextChanged += OnBindingContextChanged;
    }

    protected override void OnDetachingFrom(T bindable)
    {
        bindable.BindingContextChanged -= OnBindingContextChanged;
        AssociatedObject = null;
        base.OnDetachingFrom(bindable);
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
        => BindingContext = AssociatedObject?.BindingContext;
}