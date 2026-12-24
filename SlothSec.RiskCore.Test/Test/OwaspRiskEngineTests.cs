using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;
using Xunit;

namespace SlothSec.RiskCore.Test;

public class OwaspRiskEngineTests
{
    private readonly OwaspRiskEngine _engine = new();

    [Fact]
    public void CalculateDetailed_HighLikelihoodAndHighImpact_ReturnsCritical()
    {
        var input = new OwaspRiskInput
        {
            // Likelihood factors (average = 8.0 -> High)
            SkillLevel = 8, Motive = 8, Opportunity = 8, Size = 8,
            EaseOfDiscovery = 8, EaseOfExploit = 8, Awareness = 8, IntrusionDetection = 8,

            // Technical & Business Impact factors (average = 7.5 -> High)
            LossOfConfidentiality = 8, LossOfIntegrity = 7, LossOfAvailability = 8, LossOfAccountability = 7,
            FinancialDamage = 7, ReputationDamage = 8, NonCompliance = 7, PrivacyViolation = 8
        };

        var result = _engine.CalculateDetailed(input);

        Assert.Equal(RiskSeverity.High, result.LikelihoodLevel);
        Assert.Equal(RiskSeverity.High, result.ImpactLevel);
        Assert.Equal(RiskSeverity.Critical, result.OverallRisk);
        Assert.True(result.OverallNumericScore >= 7.0);
    }

    [Fact]
    public void CalculateDetailed_LowLikelihoodAndLowImpact_ReturnsNote()
    {
        var input = new OwaspRiskInput
        {
            SkillLevel = 1, Motive = 1, Opportunity = 1, Size = 1,
            EaseOfDiscovery = 1, EaseOfExploit = 1, Awareness = 1, IntrusionDetection = 1,
            LossOfConfidentiality = 1, LossOfIntegrity = 1, LossOfAvailability = 1, LossOfAccountability = 1,
            FinancialDamage = 0, ReputationDamage = 0, NonCompliance = 0, PrivacyViolation = 0
        };

        var result = _engine.CalculateDetailed(input);

        Assert.Equal(RiskSeverity.Note, result.OverallRisk);
    }

    [Fact]
    public void CalculateAivss_SubstantialAgenticImpact_EscalatesMediumCvssTo8Point9()
    {
        var cvss = new CvssCalculator();
        var aivss = new AivssMetrics(
            LC: AivssMetricLevel.H,
            CP: AivssMetricLevel.L,
            AP: AivssMetricLevel.N,
            RH: AivssMetricLevel.N,
            ES: AivssMetricLevel.L
        );

        var result = cvss.CalculateAivss(5.3, aivss);

        Assert.Equal(AivssEffectClass.A2, result.MinEffect);
        Assert.Equal(AivssEffectClass.A2, result.MaxEffect);
        Assert.Equal(8.9, result.MaxAivssScore);
    }
}
