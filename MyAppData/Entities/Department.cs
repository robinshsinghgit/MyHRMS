using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class Department
{
    public int DepartId { get; set; }

    public string DepartName { get; set; } = null!;

    public DateTime? EntryDate { get; set; }

    public string? EntryUser { get; set; }
}
