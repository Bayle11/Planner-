using Avalonia.Controls;

namespace PlannerUI.Views;

public partial class MainWindow : Window
{
   
    public MainWindow()
    {
        InitializeComponent()
        ; ContentControl? mainContent = this.FindControl<ContentControl>("MainContent");
MainContent.Content = new MainMenuView();
    }






    


}
