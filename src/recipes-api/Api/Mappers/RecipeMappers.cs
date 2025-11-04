using MealHub.Contracts.Recipes;
using RecipesApi.Domain;

namespace RecipesApi.Api.Mappers;

public static class RecipeMappers
{
    public static RecipeResponse ToResponse(this Recipe r) =>
    new()
    {
        Id = r.Id,
        Name = r.Name,
        Tags = [.. r.Tags],
        Ingredients = [.. r.Ingredients.Select(i => i.ToDto())]
    };
                            
    static IngredientDto ToDto(this Ingredient i) =>
    new()
    {
        Name = i.Name,
        Quantity = i.Quantity,
        Unit = i.Unit
    };

}
