using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Controls.Primitives;
using PlannerUI.Models;
namespace PlannerUI.Views;

public partial class CreateTaskView : UserControl
{
    private readonly TaskManager _taskManager = AppState.TaskManager;
    private int _selectedDay = -1;
    private bool _isCreating = false;
    public CreateTaskView()

    {
        InitializeComponent();
    }
    private void ResetDayButtons()
    {
        MondayButton.IsChecked = false;
        TuesdayButton.IsChecked = false;
        WednesdayButton.IsChecked = false;
        ThursdayButton.IsChecked = false;
        FridayButton.IsChecked = false;
        SaturdayButton.IsChecked = false;
        SundayButton.IsChecked = false;

        MondayButton.Background = null;
        TuesdayButton.Background = null;
        WednesdayButton.Background = null;
        ThursdayButton.Background = null;
        FridayButton.Background = null;
        SaturdayButton.Background = null;
        SundayButton.Background = null;


    }

 
    private void MondayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        MondayButton.IsChecked = true;

        MondayButton.Background = Brushes.LawnGreen;

        _selectedDay = 0;
    }

    private void TuesdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        TuesdayButton.IsChecked = true;

        TuesdayButton.Background = Brushes.LawnGreen;

        _selectedDay = 1;
    }

    private void WednesdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        WednesdayButton.IsChecked = true;

        WednesdayButton.Background = Brushes.LawnGreen;

        _selectedDay = 2;
    }

    private void ThursdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        ThursdayButton.IsChecked = true;

        ThursdayButton.Background = Brushes.LawnGreen;

        _selectedDay = 3;
    }

    private void FridayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        FridayButton.IsChecked = true;

        FridayButton.Background = Brushes.LawnGreen;
        _selectedDay = 4;
    }

    private void SaturdayButton_Click(object? sender, RoutedEventArgs e)
    {


        ResetDayButtons();
        SaturdayButton.IsChecked = true;

        SaturdayButton.Background = Brushes.LawnGreen;
        _selectedDay = 5;
    }

    private void SundayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        SundayButton.IsChecked = true;

        SundayButton.Background = Brushes.LawnGreen;
        _selectedDay = 6;
    }


    private void AddTaskButton_Click(object? sender, RoutedEventArgs e)
    {

       
        if (_selectedDay == -1)
        {
            ResultsMessageText.Text = "Välj en dag först.";
            return;
        }
        string name = TaskNameBox.Text ?? "";
        string location = LocationBox.Text ?? "";
        string timeText = DurationBox.Text ?? "";

    

        if (!TimeSpan.TryParse(timeText, out TimeSpan duration)){
            ResultsMessageText.Text = "Skriv tid i formatet 00:00";

            return;
        }
        if (duration <= TimeSpan.Zero)
        {
            ResultsMessageText.Text = "Sätt en giltig tid";
                return;
        }
        var result = _taskManager.AddTask(name, duration,location, _selectedDay);
        ResultsMessageText.Text = result.message;
        TaskNameBox.Text = "";
        LocationBox.Text = "";
        DurationBox.Text = "";

    }
    private void BackToMenuButton_Click(object? sender, RoutedEventArgs e)
    {
        Window? window = TopLevel.GetTopLevel(this) as Window;

        if (window is MainWindow mainWindow)
        {
            ContentControl? mainContent = mainWindow.FindControl<ContentControl>("MainContent");

            if (mainContent is not null)
            {
                mainContent.Content = new MainMenuView();
            }
        }
    }
}
