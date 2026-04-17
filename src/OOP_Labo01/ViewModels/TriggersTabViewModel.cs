using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Вкладка с триггерами: флаги и счётчик для демонстрации в XAML-стилях.
/// </summary>
public partial class TriggersTabViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isAlert;

    [ObservableProperty]
    private int _clickCount;

    [RelayCommand]
    private void ToggleAlert() => IsAlert = !IsAlert;

    [RelayCommand]
    private void Increment() => ClickCount++;
}
