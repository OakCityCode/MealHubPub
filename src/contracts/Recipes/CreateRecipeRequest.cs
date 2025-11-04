namespace MealHub.Contracts.Recipes;

public class CreateRecipeRequest
{
    public string Name { get; set; } = string.Empty;
    public List<IngredientDto> Ingredients { get; set; } = [];
    public List<string>? Tags { get; set; } = [];
}