namespace PlannerApi.Domain;

using MealHub.Contracts.Shared;

public class PlannedMeal
{
    public int Id { get; set; }
    public int Day { get; set; }
    public MealSlot Slot { get; set; }
    public Guid RecipeId { get; set; }
    public string? Notes { get; set; }
    public Guid WeeklyPlanId { get; set; }
}