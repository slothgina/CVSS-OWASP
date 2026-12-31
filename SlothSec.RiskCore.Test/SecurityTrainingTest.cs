using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;
using Xunit;

namespace SlothSec.RiskCore.Test;

public class SecurityTrainingTests
{
    private readonly SecurityTrainingService _training = new();

    [Fact]
    public void GetAllLessons_ReturnsAllTenFrameworkAndToolGuides()
    {
        var lessons = _training.GetAllLessons();

        Assert.Equal(10, lessons.Count);
        Assert.Contains(lessons, l => l.Code == "AIVSS: LC");
        Assert.Contains(lessons, l => l.Code == "CVSS 4.0: Impact");
        Assert.Contains(lessons, l => l.Code == "OWASP: Likelihood");
        Assert.Contains(lessons, l => l.Code == "Threat Intel: AbuseIP");
    }

    [Fact]
    public void GetInteractiveScenarios_ReturnsFourCompleteScenarios()
    {
        var scenarios = _training.GetInteractiveScenarios();

        Assert.Equal(4, scenarios.Count);
        Assert.All(scenarios, s =>
        {
            Assert.False(string.IsNullOrWhiteSpace(s.CombinedVector));
            Assert.NotEmpty(s.ActionableFixes);
        });
    }

    [Fact]
    public void GetDynamicRemediation_FlagsElevatedAgenticMetrics()
    {
        var metrics = new AivssMetrics(
            LC: AivssMetricLevel.H,
            CP: AivssMetricLevel.N,
            AP: AivssMetricLevel.L,
            RH: AivssMetricLevel.N,
            ES: AivssMetricLevel.H
        );

        var tips = _training.GetDynamicRemediation(metrics);

        Assert.Equal(3, tips.Count);
        Assert.Contains(tips, t => t.Contains("Language-Mediated Control"));
        Assert.Contains(tips, t => t.Contains("Agentic Control Propagation"));
        Assert.Contains(tips, t => t.Contains("Extension Binding Surface"));
    }

    [Fact]
    public void GetDynamicRemediation_WhenAllNone_ReturnsStandardAppSecGuidance()
    {
        var metrics = new AivssMetrics(
            AivssMetricLevel.N,
            AivssMetricLevel.N,
            AivssMetricLevel.N,
            AivssMetricLevel.N,
            AivssMetricLevel.N
        );

        var tips = _training.GetDynamicRemediation(metrics);

        Assert.Single(tips);
        Assert.Contains("Standard Web/AppSec Scope (A0)", tips[0]);
    }
}
