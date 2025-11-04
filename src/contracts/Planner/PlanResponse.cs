namespace MealHub.Contracts.Planner;

public class PlanResponse
{
    public Guid Id { get; set; }
    public DateOnly WeekOf { get; set; }
    public List<MealDto> Meals { get; set; } = [];
}