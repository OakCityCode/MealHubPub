using System.Net.Http.Json;
using WebFrontend.Models;

namespace WebFrontend.Services;

public class PlannerClient(HttpClient http) : IPlannerClient
{
    private readonly HttpClient _http = http;

    public async Task<List<WeeklyPlanDto>> GetRecentPlansAsync(CancellationToken ct = default)
    {
        // assuming you add or already have GET /plans in planner-api
        // If you don't yet, we can fake this later.
        var plans = await _http.GetFromJsonAsync<List<WeeklyPlanDto>>("/plans", ct);
        return plans ?? [];
    }

    public async Task<WeeklyPlanDto?> GetPlanAsync(Guid id, CancellationToken ct = default)
    {
        return await _http.GetFromJsonAsync<WeeklyPlanDto>($"/plans/{id}", ct);
    }

    public async Task<List<RecipeSummaryDto>> GetPlanRecipesAsync(Guid id, CancellationToken ct = default)
    {
        var items = await _http.GetFromJsonAsync<List<RecipeSummaryDto>>($"/plans/{id}/recipes", ct);
        return items ?? new List<RecipeSummaryDto>();
    }
}
