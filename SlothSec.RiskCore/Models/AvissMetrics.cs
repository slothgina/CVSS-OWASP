namespace SlothSec.RiskCore.Models;

using System;
using System.Collections.Generic;
using System.Linq;

public enum AivssMetricLevel { X, N, L, H }
public enum AivssEffectClass { A0, AX, A1, A2 }

public record AivssMetrics(
    AivssMetricLevel LC = AivssMetricLevel.X, // Language-Mediated Control
    AivssMetricLevel CP = AivssMetricLevel.X, // Context Persistence
    AivssMetricLevel AP = AivssMetricLevel.X, // Agentic Control Propagation
    AivssMetricLevel RH = AivssMetricLevel.X, // Reward Hacking
    AivssMetricLevel ES = AivssMetricLevel.X  // Extension Binding Surface
);

public record AivssScoreResult(
    double CvssScore,
    AivssEffectClass MinEffect,
    AivssEffectClass MaxEffect,
    double MinAivssScore,
    double MaxAivssScore,
    string CombinedVector
);
