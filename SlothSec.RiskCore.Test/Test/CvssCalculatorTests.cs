using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;
using Xunit;

namespace SlothSec.RiskCore.Test;

public class CvssCalculatorTests
{
    private readonly CvssCalculator _calculator = new();

    [Fact]
    public void CalculateCvssV4FromVector_NoImpact_ReturnsZero()
    {
        var vector = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:N/VI:N/VA:N/SC:N/SI:N/SA:N";
        var score = _calculator.CalculateCvssV4FromVector(vector);

        Assert.Equal(0.0, score);
    }

    [Fact]
    public void CalculateCvssV4FromVector_HighNetworkImpact_ReturnsHighOrCritical()
    {
        var vector = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:H/VI:H/VA:H/SC:H/SI:H/SA:H";
        var score = _calculator.CalculateCvssV4FromVector(vector);

        Assert.InRange(score, 9.0, 10.0);
    }

    [Fact]
    public void CalculateFromCombinedVector_ValidAivssExtension_ComputesExpectedRange()
    {
        var combined = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:L/VI:L/VA:N/SC:N/SI:N/SA:N/AIVSS:1.0/LC:H/CP:N/AP:L/RH:N/ES:L";
        var result = _calculator.CalculateFromCombinedVector(combined);

        Assert.Equal(AivssEffectClass.A2, result.MinEffect);
        Assert.Equal(AivssEffectClass.A2, result.MaxEffect);
        Assert.True(result.MaxAivssScore >= result.CvssScore);
    }

    [Fact]
    public void CalculateAivss_WithUnknownMetrics_ReturnsEffectAndScoreRange()
    {
        var aivss = new AivssMetrics(
            LC: AivssMetricLevel.X,
            CP: AivssMetricLevel.N,
            AP: AivssMetricLevel.N,
            RH: AivssMetricLevel.N,
            ES: AivssMetricLevel.N
        );

        var result = _calculator.CalculateAivss(5.0, aivss);

        Assert.Equal(AivssEffectClass.AX, result.MinEffect);
        Assert.Equal(AivssEffectClass.A2, result.MaxEffect);
        Assert.Equal(5.0, result.MinAivssScore);
        Assert.Equal(8.9, result.MaxAivssScore);
    }
}