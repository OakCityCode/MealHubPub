namespace WebFrontend.Models;

public class PlannedMealDto
{
    public Guid RecipeId { get; set; }
    public int Day { get; set; }  // 0=Mon? however you're doing it now
    public int Slot { get; set; } // breakfast/lunch/dinner enum or whatever you're using
    public string Notes { get; set; } = string.Empty;
}
