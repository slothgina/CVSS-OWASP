using System.Net.Http.Json;
using SlothSec.RiskCore.Models;

namespace SlothSec.BlazorUI.Services;

public class CvssApiService(HttpClient http)
{
    public async Task<AivssScoreResult?> CalculateAivssAsync(double cvssBaseScore, AivssMetrics aivss, string? cvssVector = null)
    {
        var payload = new { CvssBaseScore = cvssBaseScore, Aivss = aivss, CvssVector = cvssVector };
        var response = await http.PostAsJsonAsync("api/aivss/calculate", payload);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AivssScoreResult>();
    }

    public async Task<AivssScoreResult?> CalculateFromCombinedVectorAsync(string combinedVector)
    {
        var response = await http.PostAsJsonAsync("api/aivss/vector", new { CombinedVector = combinedVector });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AivssScoreResult>();
    }
}

