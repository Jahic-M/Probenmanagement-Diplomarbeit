namespace Probenmanagement.DTOs;

public class ProbeCreateDto
{
    public string Brammennummer { get; set; } = string.Empty;
    public string? Material { get; set; }
    public string Probentyp { get; set; } = string.Empty; // "50x50" oder "120"
    public int? LagerplatzId { get; set; }
    public int? ErstelltVon { get; set; }
}

