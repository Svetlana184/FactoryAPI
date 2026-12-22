using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class TypesTo
{
    public string CodeTypesTo { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int? Periods { get; set; }

    public int? TimeOfWork { get; set; }

    public bool NeedToStop { get; set; }
[JsonIgnore]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
