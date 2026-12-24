using System.Windows;
using SlothSecDesktopApp.ViewModels;

namespace SlothSecDesktopApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
