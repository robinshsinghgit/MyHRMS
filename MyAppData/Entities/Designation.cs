using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class Designation
{
    public int DesigId { get; set; }

    public string DesigName { get; set; } = null!;

    public int? DepartId { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? EntryUser { get; set; }
}
