using System.Text.Json;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;

var cvss = new CvssCalculator();
var owasp = new OwaspRiskEngine();
var training = new SecurityTrainingService();
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };

Console.WriteLine("=== SlothSec RiskCore CLI ===");
Console.WriteLine("1) Evaluate CVSS v4.0 + OWASP AIVSS v1.0 Vector");
Console.WriteLine("2) Evaluate Sample OWASP Risk Matrix");
Console.WriteLine("3) View Security Training & Remediation Guides");
Console.Write("Select option (1, 2, or 3): ");

var choice = Console.ReadLine()?.Trim();

if (choice == "1")
{
    Console.Write("Enter vector (or press Enter for sample): ");
    var input = Console.ReadLine();
    var vector = string.IsNullOrWhiteSpace(input)
        ? "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:L/VI:L/VA:N/SC:N/SI:N/SA:N/AIVSS:1.0/LC:H/CP:L/AP:N/RH:N/ES:L"
        : input.Trim();

    var res = cvss.CalculateFromCombinedVector(vector);
    Console.WriteLine($"\nCVSS v4.0 Score : {res.CvssScore:F1}");
    Console.WriteLine($"Effect Class    : {res.MinEffect}-{res.MaxEffect}");
    Console.WriteLine($"AIVSS v1.0 Score: {res.MinAivssScore:F1}-{res.MaxAivssScore:F1}");
    Console.WriteLine($"Vector          : {res.CombinedVector}");

    var parsedMetrics = ParseAivssFromVector(res.CombinedVector);
    Console.WriteLine("\nRecommended Remediation:");
    foreach (var tip in training.GetDynamicRemediation(parsedMetrics))
        Console.WriteLine($"  - {tip}");

    PromptSaveJson("slothsec-aivss-report.json", res, jsonOptions);
}
else if (choice == "2")
{
    var sample = new OwaspRiskInput
    {
        SkillLevel = 6, Motive = 7, Opportunity = 5, Size = 6,
        EaseOfDiscovery = 7, EaseOfExploit = 6, Awareness = 5, IntrusionDetection = 4,
        LossOfConfidentiality = 8, LossOfIntegrity = 7, LossOfAvailability = 6, LossOfAccountability = 5,
        FinancialDamage = 7, ReputationDamage = 8, NonCompliance = 6, PrivacyViolation = 8
    };

    var res = owasp.CalculateDetailed(sample);
    Console.WriteLine($"\nLikelihood   : {res.LikelihoodScore:F2} ({res.LikelihoodLevel})");
    Console.WriteLine($"Tech Impact  : {res.TechnicalImpactScore:F2}");
    Console.WriteLine($"Biz Impact   : {res.BusinessImpactScore:F2} ({res.ImpactLevel})");
    Console.WriteLine($"Overall Risk : {res.OverallRisk} ({res.OverallNumericScore:F2})");

    Console.WriteLine("\nRecommended Remediation:");
    foreach (var tip in training.GetOwaspRemediation(res))
        Console.WriteLine($"  - {tip}");

    PromptSaveJson("slothsec-owasp-report.json", res, jsonOptions);
}
else
{
    Console.WriteLine("\n=== Security Training & Remediation Guides ===");
    foreach (var lesson in training.GetAllLessons())
    {
        Console.WriteLine($"\n[{lesson.Code}] {lesson.Name}");
        Console.WriteLine($"  Summary : {lesson.Summary}");
        Console.WriteLine($"  Example : {lesson.RealWorldExample}");
        foreach (var fix in lesson.Mitigations)
            Console.WriteLine($"    * {fix}");
    }
}

static AivssMetrics ParseAivssFromVector(string vector)
{
    var map = vector.Split('/', StringSplitOptions.RemoveEmptyEntries)
        .Select(seg => seg.Split(':'))
        .Where(kv => kv.Length == 2)
        .ToDictionary(kv => kv[0].ToUpperInvariant(), kv => kv[1].ToUpperInvariant());

    AivssMetricLevel Read(string key) =>
        map.TryGetValue(key, out var val) && Enum.TryParse<AivssMetricLevel>(val, true, out var lvl)
            ? lvl
            : AivssMetricLevel.X;

    return new AivssMetrics(Read("LC"), Read("CP"), Read("AP"), Read("RH"), Read("ES"));
}

static void PromptSaveJson<T>(string defaultFileName, T payload, JsonSerializerOptions options)
{
    Console.Write($"\nSave JSON report as '{defaultFileName}'? (y/N): ");
    if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
    {
        File.WriteAllText(defaultFileName, JsonSerializer.Serialize(payload, options));
        Console.WriteLine($"Saved report to {Path.GetFullPath(defaultFileName)}");
    }
}

