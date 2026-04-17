using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Вкладка OneWay: статус только отображается из VM (без записи из UI в источник).
/// </summary>
public partial class OneWayTabViewModel : ObservableObject
{
    [ObservableProperty]
    private string _status = "Готово";

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private void RefreshStatus()
    {
        Status = IsBusy ? "Ожидание…" : "Готово";
        IsBusy = !IsBusy;
    }
}
