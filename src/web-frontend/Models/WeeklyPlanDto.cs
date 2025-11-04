namespace WebFrontend.Models;

public class WeeklyPlanDto
{
    public Guid Id { get; set; }
    public DateOnly WeekOf { get; set; }
    public List<PlannedMealDto> Meals { get; set; } = [];
}
