using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class MaterialsXRequest
{
    public int Id { get; set; }

    public int IdRequest { get; set; }

    public int IdMaterisals { get; set; }

    public int Quantity { get; set; }
[JsonIgnore]
    public virtual Material IdMaterisalsNavigation { get; set; } = null!;
[JsonIgnore]
    public virtual WorkOrder IdRequestNavigation { get; set; } = null!;
}
