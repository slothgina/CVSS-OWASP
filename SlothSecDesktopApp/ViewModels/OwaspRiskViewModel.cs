using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;

namespace SlothSecDesktopApp.ViewModels;

public class OwaspRiskViewModel : INotifyPropertyChanged
{
    private readonly OwaspRiskEngine _engine = new();
    private string _resultSummary = "Click Calculate to evaluate OWASP Risk.";

    public OwaspRiskInput Input { get; } = new();

    public string ResultSummary
    {
        get => _resultSummary;
        set
        {
            _resultSummary = value;
            OnPropertyChanged();
        }
    }

    public ICommand CalculateCommand { get; }

    public OwaspRiskViewModel()
    {
        CalculateCommand = new RelayCommand(_ => Calculate());
        Calculate();
    }

    public void Calculate()
    {
        var res = _engine.CalculateDetailed(Input);
        ResultSummary = $"Likelihood: {res.LikelihoodScore:F2} ({res.LikelihoodLevel}) | Impact: {res.EffectiveImpactScore:F2} ({res.ImpactLevel}) | Overall: {res.OverallRisk} ({res.OverallNumericScore:F2})";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
