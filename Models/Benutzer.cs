

namespace Probenmanagement.Models;

public class Benutzer
{
    public int BenutzerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Rolle { get; set; } = string.Empty; // BEDIENER, VORARBEITER, LABOR, ADMIN

    // Navigation
    public ICollection<Probe> ErstellteProben { get; set; } = new List<Probe>();
    public ICollection<Historie> Historien { get; set; } = new List<Historie>();
}

