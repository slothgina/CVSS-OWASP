using System.Windows.Controls;
using SlothSecDesktopApp.ViewModels;

namespace SlothSecDesktopApp.Views;

public partial class OwaspRiskView : UserControl
{
    public OwaspRiskView()
    {
        InitializeComponent();
        DataContext = new OwaspRiskViewModel();
    }
}
