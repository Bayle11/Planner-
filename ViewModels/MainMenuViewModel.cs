namespace PlannerUI.ViewModels;
using PlannerUI.Models;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


public partial class MainMenuViewModel : ObservableObject
{
    private readonly MainWindowViewModel _main;

    public MainMenuViewModel(MainWindowViewModel main)
    {
        _main = main;
    }

    [RelayCommand]
    private void OpenWeek()
    {
        _main.ShowWeek();
    }

    [RelayCommand]
    private void OpenCreateTask()
    {
        _main.ShowCreateTask();
    }

}