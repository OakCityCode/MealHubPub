using System.Net;
using System.Net.Http.Json;
using MealHub.Contracts.Recipes;

namespace PlannerApi.Infrastructure.Recipes;

public class RecipesClient(HttpClient http) : IRecipesClient
{
    public async Task<RecipeResponse?> GetRecipeAsync(Guid id, CancellationToken ct)
    {
        // GET /recipes/{id}
        var resp = await http.GetAsync($"/recipes/{id}", ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return null;
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<RecipeResponse>(cancellationToken: ct);
    }

    public async Task<IReadOnlyDictionary<Guid, RecipeResponse>> GetRecipesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var map = new Dictionary<Guid, RecipeResponse>();
        // Simple fan-out (one request per id). Later we can batch or add retry policies.
        foreach (var id in ids.Distinct())
        {
            var x = await GetRecipeAsync(id, ct);
            if (x is not null) map[id] = x;
        }
        return map;
    }
}
