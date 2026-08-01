using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class UserMenuPermission
{
    public int PermissionId { get; set; }

    public int? UserId { get; set; }

    public int? MainMenuId { get; set; }

    public int? MenuId { get; set; }

    public bool? IsActive { get; set; }

    public virtual EmployeeRegistration? User { get; set; }
}
