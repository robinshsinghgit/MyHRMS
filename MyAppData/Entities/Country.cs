using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class Country
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public string? CountryCode { get; set; }
}
