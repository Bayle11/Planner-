using Avalonia.Controls;
using Avalonia.Interactivity;
using PlannerUI.Models;
namespace PlannerUI.Views;

public partial class WeekView : UserControl
{
    private readonly TaskManager _taskManager = AppState.TaskManager;
    public WeekView()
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
    }
    private void ShowDay(int dayIndex)
    {
        
        DayDetailsPanel.Children.Clear();
        DayTitle.Content = "";
        
        var day = _taskManager.days[dayIndex];
     //   DayTitle.Content = $"{day}";
        


        if (day.WorkFromHome)
        {
            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Vakna 08:00",
                FontSize = 20,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
            });

            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Jobba hemma",
                FontSize = 20,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
            });
        }
        if (day.IsWeekend)
        {
            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Vakna 09:00",
                FontSize = 20,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
            });
        }
        else
        {
            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Vakna 07:00",
                FontSize = 20,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
            });

            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Göra sig redo 1h",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
                FontSize = 20,
            });

            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = $"{day.Pendling / 2} pendling",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
                FontSize = 20,
            });

            DayDetailsPanel.Children.Add(new TextBlock
            {
                Text = "Jobba på plats",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
                FontSize = 20,
            });
        }

      
    }
    private void Show_Task(int dayIndex)
    {
        var day = _taskManager.days[dayIndex];
        ToDo.Children.Clear();
        ToDo.Children.Add(new TextBlock
        {
            Text = "Aktiviteter:",
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
            FontSize = 20,
        });

        foreach (var task in day.Todo)
        {
            ToDo.Children.Add(new TextBlock
            {
                Text = $"{task.Name} - {task.Location} - {task.Duration}",
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
                FontSize = 20,
            });
        }
    }
    private void MondayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(0);
        ShowDay(0);
    }
    private void TuesdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(1);
        ShowDay(1);

    }

    private void WednesdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(2);
        ShowDay(2);

    }

    private void ThursdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(3);
        ShowDay(3); 

    }

    private void FridayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(4);
        ShowDay(4);

    }

    private void SaturdayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(5);
        ShowDay(5);

    }

    private void SundayButton_Click(object? sender, RoutedEventArgs e)
    {
        ResetDayButtons();
        Show_Task(6);
        ShowDay(6);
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
