using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PlannerApi.Persistence;

public class PlannerDbContextFactory : IDesignTimeDbContextFactory<PlannerDbContext>
{
    public PlannerDbContext CreateDbContext(string[] args)
    {
        // Build configuration from the project directory so we can read appsettings.Development.json
        var basePath = Directory.GetCurrentDirectory();
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var conn = config.GetConnectionString("Planner")
                   ?? "Host=localhost;Port=5434;Database=planner;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<PlannerDbContext>()
            .UseNpgsql(conn)
            .Options;

        return new PlannerDbContext(options);
    }
}
