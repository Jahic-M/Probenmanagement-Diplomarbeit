using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Probenmanagement.Data;

namespace Probenmanagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatistikController : ControllerBase
{
    private readonly ProbenContext _db;
    public StatistikController(ProbenContext db) { _db = db; }

    // GET /api/statistik
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var total = await _db.Proben.CountAsync();

        var proStatusRaw = await _db.Proben
            .Include(p => p.Status)
            .GroupBy(p => p.Status.Statusname)
            .Select(g => new { Status = g.Key, Anzahl = g.Count() })
            .ToListAsync();

        var proTyp = await _db.Proben
            .GroupBy(p => p.Probentyp)
            .Select(g => new { Typ = g.Key, Anzahl = g.Count() })
            .ToListAsync();

        // Durchlaufzeit: Zeit von angelegt bis abgeschlossen
        var abgeschlossen = await _db.Proben
            .Where(p => p.Status.Statusname == "abgeschlossen")
            .Include(p => p.Historien)
            .ToListAsync();

        double? avgDurchlaufMinuten = null;
        if (abgeschlossen.Any())
        {
            var zeiten = abgeschlossen
                .Select(p =>
                {
                    var start = p.Historien
                        .Where(h => h.NeuerStatus == "angelegt")
                        .OrderBy(h => h.GeaendertAm)
                        .FirstOrDefault()?.GeaendertAm;
                    var ende = p.Historien
                        .Where(h => h.NeuerStatus == "abgeschlossen")
                        .OrderByDescending(h => h.GeaendertAm)
                        .FirstOrDefault()?.GeaendertAm;
                    return (start, ende);
                })
                .Where(t => t.start.HasValue && t.ende.HasValue)
                .Select(t => (t.ende!.Value - t.start!.Value).TotalMinutes)
                .ToList();

            if (zeiten.Any())
                avgDurchlaufMinuten = Math.Round(zeiten.Average(), 1);
        }

        return Ok(new
        {
            GesamtProben = total,
            ProStatus = proStatusRaw,
            ProTyp = proTyp,
            DurchschnittlicheDurchlaufzeitMinuten = avgDurchlaufMinuten
        });
    }
}

