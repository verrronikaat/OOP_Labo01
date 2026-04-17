using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP_Labo01.ViewModels;

/// <summary>
/// Вкладка TwoWay: свойства UserName и Volume синхронизируются с элементами управления.
/// </summary>
public partial class TwoWayTabViewModel : ObservableObject
{
    [ObservableProperty]
    private string _userName = "Студент";

    [ObservableProperty]
    private double _volume = 40;
}
