using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class BrigadesXWorkshop
{
    public int IdBrigadesXWorkshop { get; set; }

    public int IdWorkshop { get; set; }

    public int IdBrigades { get; set; }
    [JsonIgnore]
    public virtual Brigade IdBrigadesNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Workshop IdWorkshopNavigation { get; set; } = null!;
}
