using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using MyAppBusiness.Interfaces;

namespace MyAppAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserPermissionController : ControllerBase
    {
        private readonly IUserPermissionServices _userPermissionServices;
        public UserPermissionController(IUserPermissionServices userPermissionServices)
        {
            _userPermissionServices = userPermissionServices;
        }
        [HttpPost("AddUserMenuPermission")]
        public AddUpdateDeleteResponse AddUserMenuPermission([FromBody] UserMenuPermissionRequestDTOs objReq)
        {
            AddUpdateDeleteResponse objRes = _userPermissionServices.AddUserMenuPermission(objReq);
            return objRes;
        }
        [HttpGet("GetEmployeePermissions")]
        public AddUpdateDeleteResponse GetEmployeePermissions(int employeeId)
        {
            AddUpdateDeleteResponse data = _userPermissionServices.GetEmployeePermissions(employeeId);
            return data;
        }
    }
}
