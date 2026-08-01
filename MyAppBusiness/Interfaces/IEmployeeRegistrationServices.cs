using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Interfaces
{
    public interface IEmployeeRegistrationServices
    {
        AddUpdateDeleteResponse GetEmployee(AllEmployeeRequestDTOs objreq);
        AddUpdateDeleteResponse AddEmployee(EmployeeRegistrationRequestDTOs objReq);
        AddUpdateDeleteResponse GetEmployeeById(int? EID);
        AddUpdateDeleteResponse UpdateEmployeeByEmployeeId(EmployeeRegistrationUpdateRequestDTOs objreq);
        AddUpdateDeleteResponse GetAllEmployeeForDropDwn();
    }
}
