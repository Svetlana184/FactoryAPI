using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class Schedule
{
    public int Id { get; set; }

    public string EquipmentNumber { get; set; } = null!;

    public string CodeTypesTo { get; set; } = null!;

    public DateOnly PlannedDate { get; set; }

    public string Status { get; set; } = null!;

    public int? BrigadeId { get; set; }

    public virtual Brigade? Brigade { get; set; }

    public virtual TypesTo CodeTypesToNavigation { get; set; } = null!;

    public virtual Equipment EquipmentNumberNavigation { get; set; } = null!;
}
