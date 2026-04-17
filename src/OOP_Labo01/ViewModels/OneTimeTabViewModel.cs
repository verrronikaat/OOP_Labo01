using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Вкладка OneTime: одноразовая передача значения из источника к цели.
/// </summary>
public partial class OneTimeTabViewModel : ObservableObject
{
    [ObservableProperty]
    private string _frozenLabel = "Стартовое значение для OneTime";

    [ObservableProperty]
    private string _editableVmField = "Можно менять в VM кнопкой — OneTime-поле не обновится само";

    /// <summary>
    /// Команда меняет свойство во ViewModel, чтобы увидеть отличие OneTime от TwoWay.
    /// </summary>
    [RelayCommand]
    private void BumpFrozen()
    {
        FrozenLabel = $"Новое значение из VM ({DateTime.Now:HH:mm:ss})";
    }
}
