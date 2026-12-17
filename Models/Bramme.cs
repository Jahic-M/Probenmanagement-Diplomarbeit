namespace Probenmanagement.Models;

public class Bramme
{
    public int BrammeId { get; set; }
    public string Brammennummer { get; set; } = string.Empty;
    public string? Material { get; set; }
    public DateTime ErstelltAm { get; set; } = DateTime.UtcNow;

    public ICollection<Probe> Proben { get; set; } = new List<Probe>();
}

