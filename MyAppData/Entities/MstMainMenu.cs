using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class MstMainMenu
{
    public int MainMenuId { get; set; }

    public string? MenuName { get; set; }

    public string? MenuUrl { get; set; }

    public string? Icon { get; set; }

    public int? DisplayOrder { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<MstMenu> MstMenus { get; set; } = new List<MstMenu>();
}
