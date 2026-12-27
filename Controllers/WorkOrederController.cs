using System.Diagnostics.Contracts;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/workorder")]

public class WorkOrderController : ControllerBase
{
    private readonly PostgresContext _db;

    public WorkOrderController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.WorkOrders.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var eq = await _db.WorkOrders.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }
    
} 