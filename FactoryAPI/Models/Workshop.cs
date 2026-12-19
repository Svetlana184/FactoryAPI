using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class Workshop
{
    public int IdWorkshop { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<BrigadesXWorkshop> BrigadesXWorkshops { get; set; } = new List<BrigadesXWorkshop>();

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
