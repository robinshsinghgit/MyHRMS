using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class MstDepartment
{
    public int DeptId { get; set; }

    public string DeptName { get; set; } = null!;

    public int? Status { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? EntryUser { get; set; }
}
