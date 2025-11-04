namespace MealHub.Contracts.Recipes;

public class RecipeResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<IngredientDto> Ingredients { get; set; } = [];
    public string[] Tags { get; set; } = [];
    public List<IngredientDto> IngredientDtos { get; } = [];
}