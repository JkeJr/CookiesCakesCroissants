using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

/// <summary>Variant 390: O5 quantity limits. Shared general pickup validations remain in effect.</summary>
public sealed class DalySchedulingService
{
    public const int GuestItemLimit = 6;
    public const int SignedInItemLimit = 24;
    public DateTime EarliestPickup(DateTime orderedAt) => orderedAt.AddHours(24);

    public (bool IsValid, string Message) ValidatePickup(DateTime orderedAt, DateTime pickupAt)
    {
        if (pickupAt < orderedAt.AddHours(24)) return (false, "Pickup must be at least 24 hours after the order is placed.");
        if (pickupAt > orderedAt.AddDays(30)) return (false, "Pickup must be within the next 30 days.");
        if (pickupAt.Date == new DateTime(pickupAt.Year, 12, 25)) return (false, "The bakery is closed on December 25.");
        // Thanksgiving is the fourth Thursday in November.
        var thanksgiving = FourthThursdayOfNovember(pickupAt.Year);
        if (pickupAt.Date == thanksgiving) return (false, "The bakery is closed on Thanksgiving Day.");
        return (true, "Pickup time is valid.");
    }

    public (bool IsValid, string Message) ValidateQuantities(IEnumerable<DalyOrderItem> items, bool signedIn)
    {
        var limit = signedIn ? SignedInItemLimit : GuestItemLimit;
        foreach (var item in items)
        {
            if (item.Quantity < 1 || item.Quantity > limit)
                return (false, signedIn ? "Signed-in customers may order up to 24 of each item." : "Guests may order up to 6 of each item. Sign in to raise your limit to 24.");
        }
        return (true, "Quantities are valid.");
    }

    private static DateTime FourthThursdayOfNovember(int year)
    {
        var date = new DateTime(year, 11, 1);
        while (date.DayOfWeek != DayOfWeek.Thursday) date = date.AddDays(1);
        return date.AddDays(21);
    }
}
