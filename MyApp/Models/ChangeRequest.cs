using System;
using System.Collections.Generic;

namespace MyApp;

public partial class ChangeRequest
{
    public int IdChange { get; set; }

    public int? IdSpecItem { get; set; }

    public int? IdTask { get; set; }

    public int? IdInvoice { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public int IdCreator { get; set; }

    public int? IdApprover { get; set; }

    public virtual User? IdApproverNavigation { get; set; }

    public virtual User IdCreatorNavigation { get; set; } = null!;

    public virtual Invoice? IdInvoiceNavigation { get; set; }

    public virtual SpecificationItem? IdSpecItemNavigation { get; set; }

    public virtual Task? IdTaskNavigation { get; set; }
}
