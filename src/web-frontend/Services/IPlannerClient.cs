using WebFrontend.Models;

namespace WebFrontend.Services;

public interface IPlannerClient
{
    Task<List<WeeklyPlanDto>> GetRecentPlansAsync(CancellationToken ct = default);
    Task<WeeklyPlanDto?> GetPlanAsync(Guid id, CancellationToken ct = default);
    Task<List<RecipeSummaryDto>> GetPlanRecipesAsync(Guid id, CancellationToken ct = default);
}
