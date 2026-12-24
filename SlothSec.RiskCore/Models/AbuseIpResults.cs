namespace SlothSec.RiskCore.Models;

public class AbuseIpResult
{
    public AbuseIpData? Data { get; set; }

    public string? IpAddress => Data?.IpAddress;
    public string? CountryName => Data?.CountryCode;
    public string? UsageType => Data?.UsageType;
    public int ConfidenceScore => Data?.AbuseConfidenceScore ?? 0;
    public bool IsWhitelisted => Data?.IsWhiteListed ?? false;
    public int TotalReports => Data?.TotalReports ?? 0;
    public DateTime? LastReportedAt => Data?.LastReportedAt;
}

public class AbuseIpData
{
    public string? IpAddress { get; set; }
    public bool? IsPublic { get; set; }
    public bool? IsWhiteListed { get; set; }
    public int AbuseConfidenceScore { get; set; }
    public string? CountryCode { get; set; }
    public string? UsageType { get; set; }
    public string? Isp { get; set; }
    public string? Domain { get; set; }
    public int TotalReports { get; set; }
    public int NumDistinctUsers { get; set; }
    public DateTime? LastReportedAt { get; set; }
}
