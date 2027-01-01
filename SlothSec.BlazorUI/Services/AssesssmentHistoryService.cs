using System.Net.Http.Json;

namespace SlothSec.BlazorUI.Services;

public class AssessmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AssessmentType { get; set; } = "CVSS+AIVSS";
    public string OwnerEmail { get; set; } = "anonymous";
    public string? VectorOrSummary { get; set; }
    public double PrimaryScore { get; set; }
    public string SeverityLabel { get; set; } = string.Empty;
    public string FullJsonPayload { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class AssessmentHistoryService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public AssessmentHistoryService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["ApiAuth:ApiKey"] ?? "slothsec-dev-key-change-me";
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Add("X-Api-Key", _apiKey);
        return req;
    }

    public async Task<List<AssessmentDto>> GetAssessmentsAsync(string? ownerEmail)
    {
        var url = string.IsNullOrWhiteSpace(ownerEmail)
            ? "api/assessments"
            : $"api/assessments?ownerEmail={Uri.EscapeDataString(ownerEmail)}";

        using var req = CreateRequest(HttpMethod.Get, url);
        using var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<AssessmentDto>>() ?? [];
    }

    public async Task SaveAssessmentAsync(AssessmentDto item)
    {
        using var req = CreateRequest(HttpMethod.Post, "api/assessments");
        req.Content = JsonContent.Create(item);
        using var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();
    }

    public async Task DeleteAssessmentAsync(int id)
    {
        using var req = CreateRequest(HttpMethod.Delete, $"api/assessments/{id}");
        using var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();
    }
}
