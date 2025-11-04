namespace PlannerApi.Utils;

public class DateHelpers
{
    public static DateOnly NormalizeToMonday(DateOnly d)
    {
        // pick your convention: Monday-start week
        var diff = (int)d.DayOfWeek - (int)DayOfWeek.Monday;
        if (diff < 0) diff += 7;
        return d.AddDays(-diff);
    }

    public static bool TryParseIsoDate(string? s, out DateOnly result)
        => DateOnly.TryParseExact(s, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out result);
}
