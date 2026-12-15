using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.ResponseModelDTOs
{
    public class AllEmployeeresponseDTOs
    {
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public int? Country { get; set; }
        public string CountryName { get; set; }
        public int? State { get; set; }
        public string StateName { get; set; }
        public int? City { get; set; }
        public string CityName { get; set; }
        public string Username { get; set; }
        public decimal? Salary { get; set; }
        public string ProfileImage { get; set; }
    }
}
