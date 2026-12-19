using System;
using System.Collections.Generic;

namespace MyApp;

public partial class TaskList
{
    public int IdTaskList { get; set; }

    public int IdInvoice { get; set; }

    public string Name { get; set; } = null!;

    public decimal CompletionPercent { get; set; }

    public virtual Invoice IdInvoiceNavigation { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
