using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;

namespace SlothSecDesktopApp.Views;

public partial class CvssCalculatorView : UserControl
{
    private readonly CvssCalculator _calculator = new();
    private readonly SecurityTrainingService _training = new();
    private bool _isSyncing;

    public CvssCalculatorView()
    {
        InitializeComponent();
        SyncDropdownsFromVector(VectorBox.Text);
        Recalculate();
    }

    private void OnMetricSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing || !IsLoaded) return;

        VectorBox.Text =
            $"CVSS:4.0/AV:{GetTag(AvBox)}/AC:{GetTag(AcBox)}/AT:{GetTag(AtBox)}/PR:{GetTag(PrBox)}/UI:{GetTag(UiBox)}/" +
            $"VC:{GetTag(VcBox)}/VI:{GetTag(ViBox)}/VA:{GetTag(VaBox)}/SC:{GetTag(ScBox)}/SI:{GetTag(SiBox)}/SA:{GetTag(SaBox)}/" +
            $"AIVSS:1.0/LC:{GetTag(LcBox)}/CP:{GetTag(CpBox)}/AP:{GetTag(ApBox)}/RH:{GetTag(RhBox)}/ES:{GetTag(EsBox)}";

        Recalculate();
    }

    private void OnParseClick(object sender, RoutedEventArgs e)
    {
        SyncDropdownsFromVector(VectorBox.Text);
        Recalculate();
    }

    private void OnCopyClick(object sender, RoutedEventArgs e) =>
        Clipboard.SetText(VectorBox.Text);

    private void OnPresetPromptInjection(object sender, RoutedEventArgs e) =>
        ApplyPreset("CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:P/VC:H/VI:L/VA:N/SC:L/SI:N/SA:N/AIVSS:1.0/LC:H/CP:N/AP:L/RH:N/ES:L");

    private void OnPresetMemoryPoisoning(object sender, RoutedEventArgs e) =>
        ApplyPreset("CVSS:4.0/AV:N/AC:L/AT:P/PR:L/UI:N/VC:L/VI:H/VA:N/SC:H/SI:H/SA:N/AIVSS:1.0/LC:L/CP:H/AP:H/RH:N/ES:N");

    private void OnPresetRogueMcp(object sender, RoutedEventArgs e) =>
        ApplyPreset("CVSS:4.0/AV:N/AC:L/AT:N/PR:L/UI:N/VC:H/VI:H/VA:L/SC:H/SI:H/SA:L/AIVSS:1.0/LC:H/CP:L/AP:H/RH:L/ES:H");

    private void OnPresetStandardWeb(object sender, RoutedEventArgs e) =>
        ApplyPreset("CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:P/VC:L/VI:L/VA:N/SC:L/SI:L/SA:N/AIVSS:1.0/LC:N/CP:N/AP:N/RH:N/ES:N");

    private void ApplyPreset(string vector)
    {
        VectorBox.Text = vector;
        SyncDropdownsFromVector(vector);
        Recalculate();
    }

    private void Recalculate()
    {
        try
        {
            var result = _calculator.CalculateFromCombinedVector(VectorBox.Text);
            var metrics = new AivssMetrics(
                Enum.Parse<AivssMetricLevel>(GetTag(LcBox)),
                Enum.Parse<AivssMetricLevel>(GetTag(CpBox)),
                Enum.Parse<AivssMetricLevel>(GetTag(ApBox)),
                Enum.Parse<AivssMetricLevel>(GetTag(RhBox)),
                Enum.Parse<AivssMetricLevel>(GetTag(EsBox))
            );
            var tips = _training.GetDynamicRemediation(metrics);

            string effect = result.MinEffect == result.MaxEffect ? $"{result.MaxEffect}" : $"{result.MinEffect}-{result.MaxEffect}";
            string aivss = Math.Abs(result.MinAivssScore - result.MaxAivssScore) < 0.01
                ? $"{result.MaxAivssScore:F1}"
                : $"{result.MinAivssScore:F1}-{result.MaxAivssScore:F1}";

            OutputText.Text =
                $"CVSS v4.0: {result.CvssScore:F1}   |   Effect Class: {effect}   |   OWASP AIVSS v1.0: {aivss}\n\n" +
                "Recommended Remediation:\n• " + string.Join("\n• ", tips);
        }
        catch (Exception ex)
        {
            OutputText.Text = $"Invalid vector: {ex.Message}";
        }
    }

    private void SyncDropdownsFromVector(string vector)
    {
        if (string.IsNullOrWhiteSpace(vector)) return;
        _isSyncing = true;
        try
        {
            var map = vector.Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(seg => seg.Split(':'))
                .Where(kv => kv.Length == 2)
                .ToDictionary(kv => kv[0].ToUpperInvariant(), kv => kv[1].ToUpperInvariant());

            void SetTag(ComboBox box, string key)
            {
                if (!map.TryGetValue(key, out var val)) return;
                foreach (ComboBoxItem item in box.Items)
                {
                    if (string.Equals(item.Tag?.ToString(), val, StringComparison.OrdinalIgnoreCase))
                    {
                        box.SelectedItem = item;
                        break;
                    }
                }
            }

            SetTag(AvBox, "AV"); SetTag(AcBox, "AC"); SetTag(AtBox, "AT"); SetTag(PrBox, "PR"); SetTag(UiBox, "UI");
            SetTag(VcBox, "VC"); SetTag(ViBox, "VI"); SetTag(VaBox, "VA");
            SetTag(ScBox, "SC"); SetTag(SiBox, "SI"); SetTag(SaBox, "SA");
            SetTag(LcBox, "LC"); SetTag(CpBox, "CP"); SetTag(ApBox, "AP"); SetTag(RhBox, "RH"); SetTag(EsBox, "ES");
        }
        finally
        {
            _isSyncing = false;
        }
    }

    private static string GetTag(ComboBox box) =>
        (box.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "N";
}
