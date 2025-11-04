using MealHub.Contracts.Recipes;

namespace PlannerApi.Infrastructure.Recipes;

public interface IRecipesClient
{
    Task<RecipeResponse?> GetRecipeAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, RecipeResponse>> GetRecipesAsync(IEnumerable<Guid> ids, CancellationToken ct);
}
