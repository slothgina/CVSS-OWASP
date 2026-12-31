using System.Windows.Controls;
using SlothSec.RiskCore.Services;

namespace SlothSecDesktopApp.Views;

public partial class TrainingView : UserControl
{
    public TrainingView()
    {
        InitializeComponent();
        LessonsList.ItemsSource = new SecurityTrainingService().GetAllLessons();
    }
}
