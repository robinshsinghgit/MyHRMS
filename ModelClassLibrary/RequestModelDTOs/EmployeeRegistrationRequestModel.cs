using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.RequestModelDTOs
{
    public class EmployeeRegistrationRequestModel
    {
        public int FirstName { get; set; }
        public int LastName { get; set; }
        public int Gender { get; set; }
        public int DateOfBirth { get; set; }
        public int Email { get; set; }
        public int PhoneNumber { get; set; }
        public int AddressLine1 { get; set; }
        public int AddressLine2 { get; set; }
    }
}
