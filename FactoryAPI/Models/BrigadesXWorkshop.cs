using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class BrigadesXWorkshop
{
    public int IdBrigadesXWorkshop { get; set; }

    public int IdWorkshop { get; set; }

    public int IdBrigades { get; set; }

    public virtual Brigade IdBrigadesNavigation { get; set; } = null!;

    public virtual Workshop IdWorkshopNavigation { get; set; } = null!;
}
