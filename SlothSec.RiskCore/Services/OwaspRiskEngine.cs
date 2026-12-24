using System;
using SlothSec.RiskCore.Interfaces;
using SlothSec.RiskCore.Models;

namespace SlothSec.RiskCore.Services;

public class OwaspRiskEngine : IOwaspRiskEngine
{
    // Preserves existing callers expecting a single numeric risk score (0.0 - 9.0)
    public double CalculateRisk(OwaspRiskInput input) =>
        CalculateDetailed(input).OverallNumericScore;

    public OwaspRiskResult CalculateDetailed(OwaspRiskInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        int[] likelihoodFactors =
        [
            input.SkillLevel, input.Motive, input.Opportunity, input.Size,
            input.EaseOfDiscovery, input.EaseOfExploit, input.Awareness, input.IntrusionDetection
        ];

        int[] techImpactFactors =
        [
            input.LossOfConfidentiality, input.LossOfIntegrity,
            input.LossOfAvailability, input.LossOfAccountability
        ];

        int[] bizImpactFactors =
        [
            input.FinancialDamage, input.ReputationDamage,
            input.NonCompliance, input.PrivacyViolation
        ];

        foreach (int f in likelihoodFactors) ValidateRange(f);
        foreach (int f in techImpactFactors) ValidateRange(f);
        foreach (int f in bizImpactFactors) ValidateRange(f);

        double likelihood = Math.Round(Average(likelihoodFactors), 2);
        double techImpact = Math.Round(Average(techImpactFactors), 2);
        double bizImpact = Math.Round(Average(bizImpactFactors), 2);

        double effectiveImpact = bizImpact > 0 ? Math.Max(techImpact, bizImpact) : techImpact;

        var likelihoodLevel = ClassifyBand(likelihood);
        var impactLevel = ClassifyBand(effectiveImpact);
        var overall = CombineMatrix(likelihoodLevel, impactLevel);

        return new OwaspRiskResult(
            LikelihoodScore: likelihood,
            LikelihoodLevel: likelihoodLevel,
            TechnicalImpactScore: techImpact,
            BusinessImpactScore: bizImpact,
            EffectiveImpactScore: effectiveImpact,
            ImpactLevel: impactLevel,
            OverallRisk: overall,
            OverallNumericScore: Math.Round((likelihood + effectiveImpact) / 2.0, 2)
        );
    }

    private static RiskSeverity ClassifyBand(double score) => score switch
    {
        < 3.0 => RiskSeverity.Low,
        < 6.0 => RiskSeverity.Medium,
        _ => RiskSeverity.High
    };

    private static RiskSeverity CombineMatrix(RiskSeverity likelihood, RiskSeverity impact) =>
        (likelihood, impact) switch
        {
            (RiskSeverity.Low, RiskSeverity.Low) => RiskSeverity.Note,
            (RiskSeverity.Low, RiskSeverity.Medium) => RiskSeverity.Low,
            (RiskSeverity.Low, RiskSeverity.High) => RiskSeverity.Medium,
            (RiskSeverity.Medium, RiskSeverity.Low) => RiskSeverity.Low,
            (RiskSeverity.Medium, RiskSeverity.Medium) => RiskSeverity.Medium,
            (RiskSeverity.Medium, RiskSeverity.High) => RiskSeverity.High,
            (RiskSeverity.High, RiskSeverity.Low) => RiskSeverity.Medium,
            (RiskSeverity.High, RiskSeverity.Medium) => RiskSeverity.High,
            (RiskSeverity.High, RiskSeverity.High) => RiskSeverity.Critical,
            _ => RiskSeverity.Note
        };

    private static double Average(int[] values)
    {
        double sum = 0;
        foreach (int v in values) sum += v;
        return sum / values.Length;
    }

    private static void ValidateRange(int value)
    {
        if (value < 0 || value > 9)
            throw new ArgumentOutOfRangeException(nameof(value), "OWASP Risk factors must be between 0 and 9.");
    }
}
