using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactoryAPI;

public partial class Journal
{
    public int Id { get; set; }

    public int? IdUsers { get; set; }

    public string EntityId { get; set; } = null!;

    public string TypeOfEntity { get; set; } = null!;

    public string? TypeOfAction { get; set; }

    public string? PreviousZnachenie { get; set; }

    public string? NewZnachenie { get; set; }

    public DateTime DateAndTimeOperation { get; set; }
[JsonIgnore]
    public virtual User? IdUsersNavigation { get; set; }
}
