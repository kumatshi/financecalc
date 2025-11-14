using System.Windows;

namespace exam;

public partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; set; }

    public MainWindow()
    {
        
        ViewModel = new MainViewModel();
        DataContext = ViewModel;
    }
}
