namespace OliveBranchBakes.Models;

public sealed class DalyCustomer
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public int PreviousOrderCount { get; set; }
}
