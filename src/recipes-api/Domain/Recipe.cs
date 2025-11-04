namespace RecipesApi.Domain;

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = default!;
    public List<Ingredient> Ingredients { get; set; } = new();
    public string[] Tags { get; set; } = Array.Empty<string>();
}