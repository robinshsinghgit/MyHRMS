using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class MstDesignation
{
    public int DesigId { get; set; }

    public string DesigName { get; set; } = null!;

    public int DeptId { get; set; }

    public int? Status { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? EntryUser { get; set; }
}
