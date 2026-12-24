using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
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
    public ICommand CopyMarkdownCommand { get; }
    public ICommand ExportJsonCommand { get; }

    public OwaspRiskViewModel()
    {
        CalculateCommand = new RelayCommand(_ => Calculate());
        CopyMarkdownCommand = new RelayCommand(_ => CopyMarkdown());
        ExportJsonCommand = new RelayCommand(_ => ExportJson());
        Calculate();
    }

    public void Calculate()
    {
        var res = _engine.CalculateDetailed(Input);
        ResultSummary =
            $"Likelihood: {res.LikelihoodScore:F2} ({res.LikelihoodLevel}) | " +
            $"Tech Impact: {res.TechnicalImpactScore:F2} | " +
            $"Biz Impact: {res.BusinessImpactScore:F2} ({res.ImpactLevel}) | " +
            $"Overall: {res.OverallRisk} ({res.OverallNumericScore:F2})";
    }

    private void CopyMarkdown()
    {
        var res = _engine.CalculateDetailed(Input);
        string md = $"""
            ## OWASP Risk Rating Assessment
            - **Likelihood:** {res.LikelihoodScore:F2} ({res.LikelihoodLevel})
            - **Technical Impact:** {res.TechnicalImpactScore:F2}
            - **Business Impact:** {res.BusinessImpactScore:F2} ({res.ImpactLevel})
            - **Overall Risk:** {res.OverallRisk} ({res.OverallNumericScore:F2})
            """;
        Clipboard.SetText(md);
    }

    private void ExportJson()
    {
        var res = _engine.CalculateDetailed(Input);
        var dialog = new SaveFileDialog
        {
            FileName = "slothsec-owasp-report.json",
            Filter = "JSON files (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            string json = JsonSerializer.Serialize(res, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dialog.FileName, json);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
