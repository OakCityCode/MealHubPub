namespace MealHub.Contracts.Planner;

using MealHub.Contracts.Shared;

public class WeeklyPlanDto
{
    public Guid Id { get; set; }
    public DateOnly WeekOf { get; set; }
    public List<MealDto> Meals { get; set; } = [];
}   