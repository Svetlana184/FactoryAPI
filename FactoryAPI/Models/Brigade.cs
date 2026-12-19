using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class Brigade
{
    public int CodeBrigade { get; set; }

    public string Name { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public virtual ICollection<BrigadesXWorkshop> BrigadesXWorkshops { get; set; } = new List<BrigadesXWorkshop>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
