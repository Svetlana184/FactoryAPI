using Microsoft.AspNetCore.Mvc;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly PostgresContext db;
    public EquipmentController(PostgresContext _db) => db = _db;

    [HttpGet]
    public IQueryable GetAllEquipment()
    {
        var query = db.Equipments.AsQueryable();
        return query;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var eq = await db.Equipments.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }

    [HttpGet("{id}/orders")]
    public IQueryable GetHistoryOrders(string id)
    {
        var data = db.WorkOrders
            .Where(o => o.EquipmentNumber == id)
            .AsQueryable();
        return data;
    }

    [HttpGet("{id}/schedule")]
    public IQueryable GetHistorySchedule(string id)
    {
        var data = db.Schedules
            .Where(s => s.EquipmentNumber == id)
            .AsQueryable();
        return data;
    }
}
