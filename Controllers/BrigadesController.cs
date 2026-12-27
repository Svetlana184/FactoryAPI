using System.Diagnostics.Contracts;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/brigade")]

public class BrigadesController : ControllerBase
{
    private readonly PostgresContext _db;

    public BrigadesController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Brigades.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var eq = await _db.Brigades.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }
    
} 