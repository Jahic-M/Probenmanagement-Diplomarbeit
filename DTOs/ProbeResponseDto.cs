namespace Probenmanagement.DTOs;

public class ProbeResponseDto
{
    public int ProbeId { get; set; }
    public string Brammennummer { get; set; } = string.Empty;
    public string Probentyp { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Lagerplatz { get; set; }
    public DateTime ErstelltAm { get; set; }
    public List<HistorieDto> Historien { get; set; } = new();
}

public class HistorieDto
{
    public string? AlterStatus { get; set; }
    public string? NeuerStatus { get; set; }
    public DateTime GeaendertAm { get; set; }
}

