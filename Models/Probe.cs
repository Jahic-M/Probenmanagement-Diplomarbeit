

namespace Probenmanagement.Models;

public class Probe
{
    public int ProbeId { get; set; }
    public int BrammeId { get; set; }
    public string Probentyp { get; set; } = string.Empty; // "50x50" oder "120"
    public int StatusId { get; set; }
    public int? LagerplatzId { get; set; }
    public int? ErstelltVon { get; set; }
    public DateTime ErstelltAm { get; set; } = DateTime.UtcNow;

    // Navigation
    public Bramme Bramme { get; set; } = null!;
    public Status Status { get; set; } = null!;
    public Lagerplatz? Lagerplatz { get; set; }
    public Benutzer? Ersteller { get; set; }
    public ICollection<Historie> Historien { get; set; } = new List<Historie>();
}
