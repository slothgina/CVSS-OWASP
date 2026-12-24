using System.Net.Http.Json;
using SlothSec.RiskCore.Models;

namespace SlothSec.BlazorUI.Services;

public class OwaspApiService(HttpClient http)
{
    public async Task<OwaspRiskResult?> CalculateDetailedAsync(OwaspRiskInput input)
    {
        var response = await http.PostAsJsonAsync("api/owasp/detailed", input);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OwaspRiskResult>();
    }
}

