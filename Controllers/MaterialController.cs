using System.Diagnostics.Contracts;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/material")]

public class MaterialsController : ControllerBase
{
    private readonly PostgresContext _db;

    public MaterialsController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Materials.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var eq = await _db.Materials.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }
    
} 