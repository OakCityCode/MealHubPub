using MealHub.Contracts.Planner;
using PlannerApi.Domain;

namespace PlannerApi.Api.Mappers;

public static class PlanMappers
{
    public static PlanResponse ToResponse(this WeeklyPlan p) =>
        new ()
        {
            WeekOf = p.WeekOf,
            Id = p.Id,
            Meals = [.. p.Meals.Select(m => m.ToDto())] 
        };

    static MealDto ToDto(this PlannedMeal i) =>
        new()
        {
            Day = i.Day,
            Slot = i.Slot,
            RecipeId = i.RecipeId,
            Notes = i.Notes ?? string.Empty
        };
}
