using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/equipment")]
public class EquipmentController : ControllerBase
{
    private readonly PostgresContext _db;
    public EquipmentController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Equipments.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var eq = await _db.Equipments.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }

    [HttpGet("{id}/orders")]
    public async Task<IActionResult> GetHistoryOrders(string id)
    {
        if (!await _db.Equipments.AnyAsync(e => e.EquipmentNumber == id))
            return NotFound("Оборудование не найдено");

        var data = await _db.WorkOrders
            .Where(o => o.EquipmentNumber == id)
            .ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id}/schedule")]
    public async Task<IActionResult> GetHistorySchedule(string id)
    {
        if (!await _db.Equipments.AnyAsync(e => e.EquipmentNumber == id))
            return NotFound("Оборудование не найдено");

        var data = await _db.Schedules
            .Where(s => s.EquipmentNumber == id)
            .ToListAsync();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Equipment eq)
    {
        if (await _db.Equipments.AnyAsync(e => e.EquipmentNumber == eq.EquipmentNumber))
            return Conflict("Оборудование с таким инвентарным номером уже существует");

        _db.Equipments.Add(eq);
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Equipment dto)
    {
        var eq = await _db.Equipments.FindAsync(id);
        if (eq is null) return NotFound();

        eq.Name = dto.Name;
        eq.Model = dto.Model;
        eq.ZavodNumber = dto.ZavodNumber;
        eq.CommissionDate = dto.CommissionDate;
        eq.WorkDate = dto.WorkDate;
        eq.WorkshopId = dto.WorkshopId;
        eq.Status = dto.Status;
        eq.PassportLink = dto.PassportLink;
        eq.Manufacturer = dto.Manufacturer;
        eq.GarantiaDate = dto.GarantiaDate;

        await _db.SaveChangesAsync();
        return Ok(eq);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var eq = await _db.Equipments.FindAsync(id);
        if (eq is null) return NotFound();

        if (await _db.WorkOrders.AnyAsync(o => o.EquipmentNumber == id))
            return Conflict("Оборудование нельзя удалить, так как у него есть связанные заявки");
        if (await _db.Schedules.AnyAsync(o => o.EquipmentNumber == id))
            return Conflict("Оборудование нельзя удалить, так как у него есть связанное расписание");

        _db.Equipments.Remove(eq);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}