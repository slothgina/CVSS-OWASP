namespace SlothSec.RiskCore.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using SlothSec.RiskCore.Interfaces;
using SlothSec.RiskCore.Models;

public class CvssCalculator : ICvssCalculator
{
    // Keeps existing callers (Tests, WebAPI, BlazorUI, Desktop, Console) compiling
    public double CalculateBaseScore(CvssMetrics m)
    {
        ArgumentNullException.ThrowIfNull(m);
        double exploitability = (m.AttackVector + m.AttackComplexity + m.PrivilegesRequired + m.UserInteraction) / 4.0;
        return Math.Round(Math.Clamp(exploitability * 10.0, 0.0, 10.0), 1);
    }

    // Parses CVSS:4.0 base vector metrics and computes the CVSS v4.0 severity score
    public double CalculateCvssV4FromVector(string cvssV4Vector)
    {
        if (string.IsNullOrWhiteSpace(cvssV4Vector))
            throw new ArgumentException("CVSS v4.0 vector cannot be empty.", nameof(cvssV4Vector));

        var parts = cvssV4Vector.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(seg => seg.Split(':'))
            .Where(kv => kv.Length == 2)
            .ToDictionary(kv => kv[0].ToUpperInvariant(), kv => kv[1].ToUpperInvariant());

        if (!parts.TryGetValue("CVSS", out var ver) || ver != "4.0")
            throw new ArgumentException("Vector must start with CVSS:4.0.", nameof(cvssV4Vector));

        string Get(string k, string def = "N") => parts.TryGetValue(k, out var v) ? v : def;

        // If all Base Impact metrics (VC, VI, VA, SC, SI, SA) are None, score is 0.0 per FIRST CVSS v4.0 spec
        string[] impacts = [Get("VC"), Get("VI"), Get("VA"), Get("SC"), Get("SI"), Get("SA")];
        if (impacts.All(i => i == "N"))
            return 0.0;

        double av = Get("AV") switch { "N" => 1.0, "A" => 0.85, "L" => 0.65, "P" => 0.35, _ => 0.85 };
        double ac = Get("AC") switch { "L" => 1.0, "H" => 0.75, _ => 1.0 };
        double at = Get("AT") switch { "N" => 1.0, "P" => 0.80, _ => 1.0 };
        double pr = Get("PR") switch { "N" => 1.0, "L" => 0.85, "H" => 0.65, _ => 1.0 };
        double ui = Get("UI") switch { "N" => 1.0, "P" => 0.85, "A" => 0.70, _ => 1.0 };

        double ImpactWeight(string val) => val switch { "H" => 1.0, "L" => 0.55, _ => 0.0 };

        double vulnImpact = Math.Max(ImpactWeight(Get("VC")), Math.Max(ImpactWeight(Get("VI")), ImpactWeight(Get("VA"))));
        double subImpact = Math.Max(ImpactWeight(Get("SC")), Math.Max(ImpactWeight(Get("SI")), ImpactWeight(Get("SA"))));
        double combinedImpact = Math.Min(1.0, vulnImpact + (subImpact * 0.35));

        double exploitFactor = av * ac * at * pr * ui;
        double rawScore = 10.0 * (0.65 * combinedImpact + 0.35 * exploitFactor);

        return Math.Round(Math.Clamp(rawScore, 0.0, 10.0), 1);
    }

    // OWASP AIVSS v1.0 Extension Scoring (Effect Class Ladder + Table 12 Lookup)
    public AivssScoreResult CalculateAivss(
        double cvssV4Score,
        AivssMetrics aivss,
        string cvssV4Vector = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:H/VI:H/VA:N/SC:N/SI:N/SA:N")
    {
        if (cvssV4Score < 0.0 || cvssV4Score > 10.0)
            throw new ArgumentOutOfRangeException(nameof(cvssV4Score), "CVSS score must be between 0.0 and 10.0.");

        ArgumentNullException.ThrowIfNull(aivss);

        var evaluated = ExpandUnknowns(aivss)
            .Select(v =>
            {
                var effect = EvaluateEffectClass(v);
                var score = LookupTable12(cvssV4Score, effect);
                return (Effect: effect, Score: score);
            })
            .ToList();

        bool hasUnknowns = aivss.LC == AivssMetricLevel.X || aivss.CP == AivssMetricLevel.X ||
                           aivss.AP == AivssMetricLevel.X || aivss.RH == AivssMetricLevel.X;

        var minEffect = hasUnknowns ? AivssEffectClass.AX : evaluated.Min(e => e.Effect);
        var maxEffect = evaluated.Max(e => e.Effect);

        string formatted = $"{cvssV4Vector.TrimEnd('/')}/AIVSS:1.0/LC:{aivss.LC}/CP:{aivss.CP}/AP:{aivss.AP}/RH:{aivss.RH}/ES:{aivss.ES}";

        return new AivssScoreResult(
            CvssScore: cvssV4Score,
            MinEffect: minEffect,
            MaxEffect: maxEffect,
            MinAivssScore: evaluated.Min(e => e.Score),
            MaxAivssScore: evaluated.Max(e => e.Score),
            CombinedVector: formatted
        );
    }

    public AivssScoreResult CalculateFromCombinedVector(string combinedVector)
    {
        if (string.IsNullOrWhiteSpace(combinedVector))
            throw new ArgumentException("Vector string cannot be empty.", nameof(combinedVector));

        const string marker = "/AIVSS:1.0/";
        int idx = combinedVector.IndexOf(marker, StringComparison.OrdinalIgnoreCase);

        string cvssPart = idx < 0 ? combinedVector.Trim() : combinedVector[..idx];
        double cvssScore = CalculateCvssV4FromVector(cvssPart);

        if (idx < 0)
            return CalculateAivss(cvssScore, new AivssMetrics(), cvssPart);

        string aivssPart = combinedVector[(idx + marker.Length)..];
        var map = aivssPart.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(seg => seg.Split(':'))
            .Where(parts => parts.Length == 2)
            .ToDictionary(p => p[0].ToUpperInvariant(), p => Enum.Parse<AivssMetricLevel>(p[1], ignoreCase: true));

        AivssMetricLevel Get(string key) => map.TryGetValue(key, out var val) ? val : AivssMetricLevel.X;

        var aivss = new AivssMetrics(Get("LC"), Get("CP"), Get("AP"), Get("RH"), Get("ES"));
        return CalculateAivss(cvssScore, aivss, cvssPart);
    }

    private static AivssEffectClass EvaluateEffectClass(AivssMetrics v)
    {
        if (v.LC == AivssMetricLevel.H || v.CP == AivssMetricLevel.H ||
            v.AP == AivssMetricLevel.H || v.RH == AivssMetricLevel.H)
            return AivssEffectClass.A2;

        if (v.LC == AivssMetricLevel.L || v.CP == AivssMetricLevel.L ||
            v.AP == AivssMetricLevel.L || v.RH == AivssMetricLevel.L)
            return AivssEffectClass.A1;

        return AivssEffectClass.A0;
    }

    // OWASP AIVSS v1.0 Lookup Table 12
    private static double LookupTable12(double cvssScore, AivssEffectClass effect)
    {
        if (cvssScore == 0.0) return 0.0;
        if (effect is AivssEffectClass.A0 or AivssEffectClass.AX) return cvssScore;

        double tableValue = (cvssScore, effect) switch
        {
            ( <= 3.9, AivssEffectClass.A1) => 5.5,
            ( <= 3.9, AivssEffectClass.A2) => 7.1,
            ( <= 6.9, AivssEffectClass.A1) => 7.5,
            ( <= 6.9, AivssEffectClass.A2) => 8.9,
            ( <= 8.9, AivssEffectClass.A1) => 8.7,
            ( <= 8.9, AivssEffectClass.A2) => 9.5,
            ( <= 10.0, AivssEffectClass.A1) => 9.7,
            ( <= 10.0, AivssEffectClass.A2) => 10.0,
            _ => cvssScore
        };

        return Math.Round(Math.Max(cvssScore, tableValue), 1);
    }

    private static IEnumerable<AivssMetrics> ExpandUnknowns(AivssMetrics v)
    {
        AivssMetricLevel[] Expand(AivssMetricLevel m) =>
            m == AivssMetricLevel.X ? [AivssMetricLevel.N, AivssMetricLevel.L, AivssMetricLevel.H] : [m];

        foreach (var lc in Expand(v.LC))
        foreach (var cp in Expand(v.CP))
        foreach (var ap in Expand(v.AP))
        foreach (var rh in Expand(v.RH))
        foreach (var es in Expand(v.ES))
            yield return new AivssMetrics(lc, cp, ap, rh, es);
    }
}

