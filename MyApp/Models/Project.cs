using System;
using System.Collections.Generic;

namespace MyApp;

public partial class Project
{
    public int IdProject { get; set; }

    public int IdCustomer { get; set; }

    public int? IdTeam { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? IdInvoice { get; set; }

    public virtual User IdCustomerNavigation { get; set; } = null!;

    public virtual Invoice? IdInvoiceNavigation { get; set; }

    public virtual Team? IdTeamNavigation { get; set; }

    public virtual ICollection<TechnicalSpecification> TechnicalSpecifications { get; set; } = new List<TechnicalSpecification>();
}
