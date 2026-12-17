using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Probenmanagement.Data;

namespace Probenmanagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StammdatenController : ControllerBase
{
    private readonly ProbenContext _db;
    public StammdatenController(ProbenContext db) { _db = db; }

    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
        => Ok(await _db.Status.OrderBy(s => s.StatusId).ToListAsync());

    [HttpGet("lagerplaetze")]
    public async Task<IActionResult> GetLagerplaetze()
        => Ok(await _db.Lagerplaetze.OrderBy(l => l.Bezeichnung).ToListAsync());

    [HttpGet("benutzer")]
    public async Task<IActionResult> GetBenutzer()
        => Ok(await _db.Benutzer.OrderBy(b => b.Name).ToListAsync());
}
