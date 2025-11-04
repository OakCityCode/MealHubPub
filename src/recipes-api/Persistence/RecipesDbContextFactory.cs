using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RecipesApi.Persistence;

public class RecipesDbContextFactory : IDesignTimeDbContextFactory<RecipesDbContext>
{
    public RecipesDbContext CreateDbContext(string[] args)
    {
        // Build configuration from the project directory so we can read appsettings.Development.json
        var basePath = Directory.GetCurrentDirectory();
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var conn = config.GetConnectionString("Recipes")
                   ?? "Host=localhost;Port=5433;Database=recipes;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<RecipesDbContext>()
            .UseNpgsql(conn)
            .Options;

        return new RecipesDbContext(options);
    }
}
