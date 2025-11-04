using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace planner_api.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesAndSlotConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WeeklyPlans_WeekOf",
                table: "WeeklyPlans",
                column: "WeekOf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlannedMeals_Slot",
                table: "PlannedMeals",
                column: "Slot");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WeeklyPlans_WeekOf",
                table: "WeeklyPlans");

            migrationBuilder.DropIndex(
                name: "IX_PlannedMeals_Slot",
                table: "PlannedMeals");
        }
    }
}
