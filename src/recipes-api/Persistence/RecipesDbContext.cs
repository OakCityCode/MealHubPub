using Microsoft.EntityFrameworkCore;
using RecipesApi.Domain;

namespace RecipesApi.Persistence;

public class RecipesDbContext : DbContext
{
    public RecipesDbContext(DbContextOptions<RecipesDbContext> options) : base(options) {}

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(r => r.Name).IsRequired().HasMaxLength(200);
            b.Property(r => r.Tags).HasColumnType("text[]");          // Postgres array
            b.HasMany(r => r.Ingredients).WithOne().HasForeignKey(i => i.RecipeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Ingredient>(b =>
        {
            b.HasKey(i => i.Id);
            b.Property(i => i.Name).IsRequired().HasMaxLength(200);
            b.Property(i => i.Unit).HasMaxLength(32);
            b.Property(i => i.Quantity).HasColumnType("numeric(10,2)");
        });
    }
}
