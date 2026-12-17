

namespace Probenmanagement.Models;

public class Status
{
    public int StatusId { get; set; }
    public string Statusname { get; set; } = string.Empty;

    // Navigation
    public ICollection<Probe> Proben { get; set; } = new List<Probe>();
}

