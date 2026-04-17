using CommunityToolkit.Mvvm.ComponentModel;
using OOP_Labo01.Models;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Вкладка Default: демонстрация привязки без явного Mode (режим по умолчанию для свойства).
/// </summary>
public partial class DefaultBindingTabViewModel : ObservableObject
{
    [ObservableProperty]
    private string _demoText = "Текст из ViewModel";

    [ObservableProperty]
    private DemoMessage _caption = new("Подпись через модель");
}
