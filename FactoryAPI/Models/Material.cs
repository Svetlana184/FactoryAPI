using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class Material
{
    public int IdMaterials { get; set; }

    public string Name { get; set; } = null!;

    public string Units { get; set; } = null!;

    public decimal BalanceOnStore { get; set; }

    public int MinBalanceOnStore { get; set; }

    public string Point { get; set; } = null!;

    public decimal CostPerOne { get; set; }

    public string Postavshik { get; set; } = null!;

    public virtual ICollection<MaterialsXRequest> MaterialsXRequests { get; set; } = new List<MaterialsXRequest>();
}
