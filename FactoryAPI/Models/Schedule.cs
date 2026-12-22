using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class Schedule
{
    public int Id { get; set; }

    public string EquipmentNumber { get; set; } = null!;

    public string CodeTypesTo { get; set; } = null!;

    public DateOnly PlannedDate { get; set; }

    public string Status { get; set; } = null!;

    public int? BrigadeId { get; set; }
[JsonIgnore]
    public virtual Brigade? Brigade { get; set; }
[JsonIgnore]
    public virtual TypesTo CodeTypesToNavigation { get; set; } = null!;
[JsonIgnore]
    public virtual Equipment EquipmentNumberNavigation { get; set; } = null!;
}
