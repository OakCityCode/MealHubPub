namespace MealHub.Contracts.Planner;

using MealHub.Contracts.Shared;

public class MealDto
{
    public Guid RecipeId { get; set; }
    public int Day { get; set; }
    public MealSlot Slot { get; set; }
    public string Notes { get; set; } = string.Empty;
}