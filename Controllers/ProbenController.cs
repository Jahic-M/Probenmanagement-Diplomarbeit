using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Probenmanagement.Data;
using Probenmanagement.DTOs;
using Probenmanagement.Models;

namespace Probenmanagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProbenController : ControllerBase
{
    private readonly ProbenContext _db;

    public ProbenController(ProbenContext db)
    {
        _db = db;
    }

    // GET /api/proben?q=BBN&statusId=1&probentyp=50x50&page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? q, int? statusId, string? probentyp,
        int page = 1, int pageSize = 20)
    {
        var query = _db.Proben
            .Include(p => p.Bramme)
            .Include(p => p.Status)
            .Include(p => p.Lagerplatz)
            .AsQueryable();

        if (!string.IsNullOrEmpty(q))
            query = query.Where(p => p.Bramme.Brammennummer.Contains(q));

        if (statusId.HasValue)
            query = query.Where(p => p.StatusId == statusId.Value);

        if (!string.IsNullOrEmpty(probentyp))
            query = query.Where(p => p.Probentyp == probentyp);

        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(p => p.ProbeId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProbeResponseDto
            {
                ProbeId = p.ProbeId,
                Brammennummer = p.Bramme.Brammennummer,
                Probentyp = p.Probentyp,
                Status = p.Status.Statusname,
                Lagerplatz = p.Lagerplatz != null ? p.Lagerplatz.Bezeichnung : null,
                ErstelltAm = p.ErstelltAm
            })
            .ToListAsync();

        return Ok(new { data, page, pageSize, total });
    }

    // GET /api/proben/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var probe = await _db.Proben
            .Include(p => p.Bramme)
            .Include(p => p.Status)
            .Include(p => p.Lagerplatz)
            .Include(p => p.Historien)
            .FirstOrDefaultAsync(p => p.ProbeId == id);

        if (probe == null) return NotFound(new { error = "Probe nicht gefunden" });

        var dto = new ProbeResponseDto
        {
            ProbeId = probe.ProbeId,
            Brammennummer = probe.Bramme.Brammennummer,
            Probentyp = probe.Probentyp,
            Status = probe.Status.Statusname,
            Lagerplatz = probe.Lagerplatz?.Bezeichnung,
            ErstelltAm = probe.ErstelltAm,
            Historien = probe.Historien
                .OrderByDescending(h => h.HistorieId)
                .Select(h => new HistorieDto
                {
                    AlterStatus = h.AlterStatus,
                    NeuerStatus = h.NeuerStatus,
                    GeaendertAm = h.GeaendertAm
                }).ToList()
        };

        return Ok(dto);
    }

    // POST /api/proben
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProbeCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Brammennummer))
            return BadRequest(new { error = "Brammennummer darf nicht leer sein" });

        if (dto.Probentyp != "50x50" && dto.Probentyp != "120")
            return BadRequest(new { error = "Probentyp muss '50x50' oder '120' sein" });

        // Bramme holen oder neu anlegen
        var bramme = await _db.Brammen
            .FirstOrDefaultAsync(b => b.Brammennummer == dto.Brammennummer);

        if (bramme == null)
        {
            bramme = new Bramme
            {
                Brammennummer = dto.Brammennummer,
                Material = dto.Material
            };
            _db.Brammen.Add(bramme);
            await _db.SaveChangesAsync();
        }

        // Default-Status "angelegt"
        var status = await _db.Status.FirstOrDefaultAsync(s => s.Statusname == "angelegt");
        if (status == null) return StatusCode(500, new { error = "Status 'angelegt' nicht gefunden" });

        var probe = new Probe
        {
            BrammeId = bramme.BrammeId,
            Probentyp = dto.Probentyp,
            StatusId = status.StatusId,
            LagerplatzId = dto.LagerplatzId,
            ErstelltVon = dto.ErstelltVon,
            ErstelltAm = DateTime.UtcNow
        };

        _db.Proben.Add(probe);
        await _db.SaveChangesAsync();

        // Initiale Historie
        _db.Historien.Add(new Historie
        {
            ProbeId = probe.ProbeId,
            AlterStatus = null,
            NeuerStatus = "angelegt",
            GeaendertVon = dto.ErstelltVon,
            GeaendertAm = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = probe.ProbeId }, new { probe.ProbeId });
    }

    // PATCH /api/proben/5/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
    {
        var probe = await _db.Proben
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.ProbeId == id);

        if (probe == null) return NotFound(new { error = "Probe nicht gefunden" });

        var neuerStatus = await _db.Status.FindAsync(dto.StatusId);
        if (neuerStatus == null) return BadRequest(new { error = "Status nicht gefunden" });

        var alterStatusname = probe.Status.Statusname;

        probe.StatusId = dto.StatusId;

        _db.Historien.Add(new Historie
        {
            ProbeId = probe.ProbeId,
            AlterStatus = alterStatusname,
            NeuerStatus = neuerStatus.Statusname,
            GeaendertVon = dto.GeaendertVon,
            GeaendertAm = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    // PATCH /api/proben/5/lagerplatz
    [HttpPatch("{id}/lagerplatz")]
    public async Task<IActionResult> UpdateLagerplatz(int id, [FromBody] LagerplatzUpdateDto dto)
    {
        var probe = await _db.Proben.FindAsync(id);
        if (probe == null) return NotFound(new { error = "Probe nicht gefunden" });

        var lager = await _db.Lagerplaetze.FindAsync(dto.LagerplatzId);
        if (lager == null) return BadRequest(new { error = "Lagerplatz nicht gefunden" });

        var alterLager = probe.LagerplatzId?.ToString() ?? "keiner";
        probe.LagerplatzId = dto.LagerplatzId;

        _db.Historien.Add(new Historie
        {
            ProbeId = probe.ProbeId,
            AlterStatus = $"Lagerplatz: {alterLager}",
            NeuerStatus = $"Lagerplatz: {lager.Bezeichnung}",
            GeaendertVon = dto.GeaendertVon,
            GeaendertAm = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }
}

