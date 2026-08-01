using System;
using System.Collections.Generic;

namespace MyAppData.Entities;

public partial class EmployeeRegistration
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public int? City { get; set; }

    public int? State { get; set; }

    public string? PostalCode { get; set; }

    public int? Country { get; set; }

    public int? Department { get; set; }

    public int? Designation { get; set; }

    public decimal? Salary { get; set; }

    public DateTime? HireDate { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? ProfileImage { get; set; }

    public virtual ICollection<UserMenuPermission> UserMenuPermissions { get; set; } = new List<UserMenuPermission>();
}
