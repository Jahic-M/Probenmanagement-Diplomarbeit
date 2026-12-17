namespace Probenmanagement.Models;

public class Historie
{
    public int HistorieId { get; set; }
    public int ProbeId { get; set; }
    public string? AlterStatus { get; set; }
    public string? NeuerStatus { get; set; }
    public DateTime GeaendertAm { get; set; } = DateTime.UtcNow;
    public int? GeaendertVon { get; set; }

    // Navigation
    public Probe Probe { get; set; } = null!;
    public Benutzer? Benutzer { get; set; }
}

