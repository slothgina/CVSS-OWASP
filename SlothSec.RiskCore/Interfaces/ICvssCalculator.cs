namespace SlothSec.RiskCore.Interfaces;

using SlothSec.RiskCore.Models;

public interface ICvssCalculator
{
    double CalculateBaseScore(CvssMetrics metrics);
    double CalculateCvssV4FromVector(string cvssV4Vector);
    AivssScoreResult CalculateAivss(double cvssV4Score, AivssMetrics aivss, string cvssV4Vector = "CVSS:4.0/AV:N/AC:L/AT:N/PR:N/UI:N/VC:H/VI:H/VA:N/SC:N/SI:N/SA:N");
    AivssScoreResult CalculateFromCombinedVector(string combinedVector);
}
