using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Главное окно: CommunityToolkit.Mvvm генерирует свойство WindowTitle из поля _windowTitle.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _windowTitle = "ЛР1 — Привязки данных WPF (MVVM + CommunityToolkit)";
}
