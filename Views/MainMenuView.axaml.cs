using Avalonia.Controls;
using Avalonia.Interactivity;
namespace PlannerUI.Views;

public partial class MainMenuView : UserControl
{
    public MainMenuView()
    {
        InitializeComponent();
    }

private void CreateTaskButton_Click(object? sender, RoutedEventArgs e)
    {
        
Window? window = TopLevel.GetTopLevel(this) as Window;

if (window is MainWindow mainWindow)
        {
            ContentControl? mainContent = mainWindow.FindControl<ContentControl>("MainContent");
         if (mainContent is not null)
            {
                mainContent.Content = new CreateTaskView();
            }   
        }

    }






private void WeekMenu_CLick(object? sender, RoutedEventArgs e)
    {
        
 Window? window = TopLevel.GetTopLevel(this) as Window;

 if (window is MainWindow mainWindow)
        {
            
            
            ContentControl? mainContent = mainWindow.FindControl<ContentControl>("MainContent");
            if (mainContent is not null)
            {
                
                 mainContent.Content = new WeekView();

            }
        }

    }












}