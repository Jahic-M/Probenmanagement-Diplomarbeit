

namespace Probenmanagement.Models;

public class Lagerplatz
{
    public int LagerplatzId { get; set; }
    public string Bezeichnung { get; set; } = string.Empty;

    // Navigation
    public ICollection<Probe> Proben { get; set; } = new List<Probe>();
}

