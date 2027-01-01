using System.ComponentModel.DataAnnotations;

namespace SlothSec.WebAPI.Data;

public class SavedAssessment
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string AssessmentType { get; set; } = "CVSS+AIVSS";

    [Required, MaxLength(100)]
    public string OwnerEmail { get; set; } = "anonymous";

    [MaxLength(250)]
    public string? VectorOrSummary { get; set; }

    public double PrimaryScore { get; set; }

    [MaxLength(40)]
    public string SeverityLabel { get; set; } = string.Empty;

    public string FullJsonPayload { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
