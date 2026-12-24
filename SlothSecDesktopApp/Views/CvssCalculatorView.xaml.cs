using System.Windows;
using System.Windows.Controls;
using SlothSec.RiskCore.Services;

namespace SlothSecDesktopApp.Views;

public partial class CvssCalculatorView : UserControl
{
    private readonly CvssCalculator _calculator = new();

    public CvssCalculatorView()
    {
        InitializeComponent();
    }

    private void OnCalculateClick(object sender, RoutedEventArgs e)
    {
        var result = _calculator.CalculateFromCombinedVector(VectorBox.Text);
        OutputText.Text = $"CVSS v4.0: {result.CvssScore:F1} | Effect: {result.MinEffect}-{result.MaxEffect} | AIVSS v1.0: {result.MinAivssScore:F1}-{result.MaxAivssScore:F1}";
    }
}
