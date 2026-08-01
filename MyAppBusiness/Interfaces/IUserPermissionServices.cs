using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Interfaces
{
    public interface IUserPermissionServices
    {
        AddUpdateDeleteResponse AddUserMenuPermission(UserMenuPermissionRequestDTOs objReq);
        AddUpdateDeleteResponse GetEmployeePermissions(int employeeId);
    }
}
