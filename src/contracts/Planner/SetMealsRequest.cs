namespace MealHub.Contracts.Planner;

public class SetMealsRequest
{
    public List<MealDto> Meals { get; set; } = [];
    public string? Notes { get; set; } = string.Empty;
    public string WeekOf { get; set; } = string.Empty;
}