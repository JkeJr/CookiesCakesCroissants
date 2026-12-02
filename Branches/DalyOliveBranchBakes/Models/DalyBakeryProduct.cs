namespace OliveBranchBakes.Models;

public sealed class DalyBakeryProduct
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "Other";
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public DateOnly? SeasonStart { get; set; }
    public DateOnly? SeasonEnd { get; set; }
    public bool IsCookieOrMuffin { get; set; }
    public bool IsPie { get; set; }
    public bool IsCake { get; set; }

    public bool IsInSeason(DateOnly date)
    {
        if (SeasonStart is null || SeasonEnd is null) return true;
        var start = SeasonStart.Value;
        var end = SeasonEnd.Value;
        var current = date.Month * 100 + date.Day;
        var startKey = start.Month * 100 + start.Day;
        var endKey = end.Month * 100 + end.Day;
        // Compare month/day so the season repeats each year, including year-crossing seasons.
        if (startKey <= endKey) return current >= startKey && current <= endKey;
        return current >= startKey || current <= endKey;
    }
}
