using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class Equipment
{
    public string EquipmentNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string ZavodNumber { get; set; } = null!;

    public DateOnly? CommissionDate { get; set; }

    public DateOnly? WorkDate { get; set; }

    public int? WorkshopId { get; set; }

    public string? Status { get; set; }

    public string? PassportLink { get; set; }

    public string Manufacturer { get; set; } = null!;

    public DateOnly? GarantiaDate { get; set; }

    public DateTime CreatedAt { get; set; }
[JsonIgnore]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
[JsonIgnore]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
[JsonIgnore]
    public virtual Workshop? Workshop { get; set; }
}
