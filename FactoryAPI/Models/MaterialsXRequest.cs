using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class MaterialsXRequest
{
    public int Id { get; set; }

    public int IdRequest { get; set; }

    public int IdMaterisals { get; set; }

    public int Quantity { get; set; }

    public virtual Material IdMaterisalsNavigation { get; set; } = null!;

    public virtual WorkOrder IdRequestNavigation { get; set; } = null!;
}
