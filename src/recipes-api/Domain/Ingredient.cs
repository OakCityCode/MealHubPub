namespace RecipesApi.Domain;

public class Ingredient
{
    public int Id { get; set; }                 // PK (int for child rows is fine)
    public string Name { get; set; } = default!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "";
    public Guid RecipeId { get; set; }          // FK
}
