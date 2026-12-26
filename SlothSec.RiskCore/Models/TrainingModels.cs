namespace SlothSec.RiskCore.Models;

using System.Collections.Generic;

public record MetricLesson(
    string Code,
    string Name,
    string Summary,
    string RealWorldExample,
    IReadOnlyList<string> Mitigations
);

public record TrainingScenario(
    string Id,
    string Title,
    string Category,
    string Description,
    string CombinedVector,
    string WhyItEscalates,
    IReadOnlyList<string> ActionableFixes
);
