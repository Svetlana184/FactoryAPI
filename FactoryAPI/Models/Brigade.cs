using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class Brigade
{
    public int CodeBrigade { get; set; }

    public string Name { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    [JsonIgnore]

    public virtual ICollection<BrigadesXWorkshop> BrigadesXWorkshops { get; set; } = new List<BrigadesXWorkshop>();
    [JsonIgnore]
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    [JsonIgnore]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    [JsonIgnore]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
