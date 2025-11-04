using MealHub.Contracts.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PlannerApi.Domain;

namespace PlannerApi.Persistence;

public class PlannerDbContext : DbContext
{
    public PlannerDbContext(DbContextOptions<PlannerDbContext> options) : base(options) {}

    public DbSet<PlannedMeal> PlannedMeals => Set<PlannedMeal>();
    public DbSet<WeeklyPlan> WeeklyPlans => Set<WeeklyPlan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var slotConverter = new ValueConverter<MealSlot, string>(
            v => v.ToString(),
            v => (MealSlot)Enum.Parse(typeof(MealSlot), v)
            );

        modelBuilder.Entity<PlannedMeal>(b =>
        {
            b.HasKey(r => r.Id);
            b.Property(r => r.Day).IsRequired();
            b.Property(r => r.Slot).IsRequired().HasMaxLength(16).HasConversion(slotConverter);
            b.Property(r => r.RecipeId).IsRequired();
            b.Property(r => r.Notes).HasMaxLength(1000);
            b.Property(r => r.WeeklyPlanId).IsRequired();
            b.HasIndex(m => m.Slot);
        });

        modelBuilder.Entity<WeeklyPlan>(b =>
        {
            b.HasKey(i => i.Id);
            b.Property(i => i.WeekOf).IsRequired();
            b.HasMany(i => i.Meals).WithOne().HasForeignKey(m => m.WeeklyPlanId)
             .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(i => i.WeekOf).IsUnique();
        });
    }
}
