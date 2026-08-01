using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class MstMenu
{
    public int MenuId { get; set; }

    public int? MainMenuId { get; set; }

    public string? SubMenuName { get; set; }

    public string? MenuUrl { get; set; }

    public int? DisplayOrder { get; set; }

    public bool? IsActive { get; set; }

    public virtual MstMainMenu? MainMenu { get; set; }
}
