namespace SlothSec.RiskCore.Models;

public enum RiskSeverity { Note, Low, Medium, High, Critical }

public class OwaspRiskInput
{
    // Threat Agent Factors (0-9)
    public int SkillLevel { get; set; } = 1;
    public int Motive { get; set; } = 1;
    public int Opportunity { get; set; } = 0;
    public int Size { get; set; } = 2;

    // Vulnerability Factors (0-9)
    public int EaseOfDiscovery { get; set; } = 1;
    public int EaseOfExploit { get; set; } = 1;
    public int Awareness { get; set; } = 1;
    public int IntrusionDetection { get; set; } = 1;

    // Technical Impact Factors (0-9)
    public int LossOfConfidentiality { get; set; } = 2;
    public int LossOfIntegrity { get; set; } = 1;
    public int LossOfAvailability { get; set; } = 1;
    public int LossOfAccountability { get; set; } = 1;

    // Business Impact Factors (0-9)
    public int FinancialDamage { get; set; } = 1;
    public int ReputationDamage { get; set; } = 1;
    public int NonCompliance { get; set; } = 2;
    public int PrivacyViolation { get; set; } = 3;
}

public record OwaspRiskResult(
    double LikelihoodScore,
    RiskSeverity LikelihoodLevel,
    double TechnicalImpactScore,
    double BusinessImpactScore,
    double EffectiveImpactScore,
    RiskSeverity ImpactLevel,
    RiskSeverity OverallRisk,
    double OverallNumericScore
);

