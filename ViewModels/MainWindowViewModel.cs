using PlannerUI.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PlannerUI.ViewModels;
public partial class MainWindowViewModel : ObservableObject
{
    private readonly TaskManager _taskmanager = new();


   [ObservableProperty]
    private object currentView;

    public MainWindowViewModel()
    {
        CurrentView = new MainMenuViewModel(this);
    }

    public void ShowMainMenu()
    {
        CurrentView = new MainMenuViewModel(this);
    }

    public void ShowWeek()
    {
        CurrentView = new WeekViewModel(this, _taskmanager);
    }

    public void ShowCreateTask()
    {
        CurrentView = new CreateTaskViewModel(this, _taskmanager);
    }



}







































