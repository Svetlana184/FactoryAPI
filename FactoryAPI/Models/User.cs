using System;
using System.Collections.Generic;

namespace FactoryAPI;

public partial class User
{
    public int IdUser { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public DateOnly? DateOfRegister { get; set; }

    public bool Status { get; set; }

    public int? IdWorkshop { get; set; }

    public int? IdBrigades { get; set; }

    public string HashPassword { get; set; } = null!;

    public int? IdRole { get; set; }

    public virtual Brigade? IdBrigadesNavigation { get; set; }

    public virtual Role? IdRoleNavigation { get; set; }

    public virtual Workshop? IdWorkshopNavigation { get; set; }

    public virtual ICollection<Journal> Journals { get; set; } = new List<Journal>();

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
