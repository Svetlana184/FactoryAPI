using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class Workshop
{
    public int IdWorkshop { get; set; }

    public string Name { get; set; } = null!;
[JsonIgnore]
    public virtual ICollection<BrigadesXWorkshop> BrigadesXWorkshops { get; set; } = new List<BrigadesXWorkshop>();
[JsonIgnore]
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
[JsonIgnore]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
