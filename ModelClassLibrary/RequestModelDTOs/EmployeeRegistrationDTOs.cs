using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.RequestModelDTOs
{
    public class EmployeeRegistrationDTOs
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public string State { get; set; }

    }
    public class EmployeeRegistrationRequestDTOs
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public int? City { get; set; }
        public int? State { get; set; }
        public string? PostalCode { get; set; }
        public int Country { get; set; }
        public int? Department { get; set; }
        public int? Designation { get; set; }
        public decimal? Salary { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? ProfilePicture { get; set; }
    }
    public class EmployeeRegistrationUpdateRequestDTOs
    {
        public int? EmployeeId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public int? City { get; set; }
        public int? State { get; set; }
        public string? PostalCode { get; set; }
        public int Country { get; set; }
        public int? Department { get; set; }
        public int? Designation { get; set; }
        public decimal? Salary { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? ProfilePicture { get; set; }
    }
}
