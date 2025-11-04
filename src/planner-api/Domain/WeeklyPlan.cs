namespace PlannerApi.Domain;

using MealHub.Contracts.Planner;

public class WeeklyPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateOnly WeekOf { get; set; } = default;
    public List<PlannedMeal> Meals { get; set; } = [];
}
