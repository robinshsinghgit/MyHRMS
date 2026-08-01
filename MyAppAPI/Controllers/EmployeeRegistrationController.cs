using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using MyAppBusiness.Interfaces;

namespace MyAppAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeRegistrationController : Controller
    {
        private readonly IEmployeeRegistrationServices _service;

        public EmployeeRegistrationController(IEmployeeRegistrationServices service)
        {
            _service = service;
        }
        [HttpPost("GetEmployee")]
        public AddUpdateDeleteResponse GetEmployee(AllEmployeeRequestDTOs objReq)
        {
            AddUpdateDeleteResponse data =  _service.GetEmployee(objReq);
            return data;
        }
        [HttpPost("AddEmployee")]
        public AddUpdateDeleteResponse AddEmployee(EmployeeRegistrationRequestDTOs objreq)
        {
            AddUpdateDeleteResponse objRes=new AddUpdateDeleteResponse();
            objRes=_service.AddEmployee(objreq);
            return objRes;
        }
        [HttpGet("GetEmployeeById")]
        public AddUpdateDeleteResponse GetEmployeeById(int? EID)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            objRes = _service.GetEmployeeById(EID);
            return objRes;
        }
        [HttpPost("UpdateEmployeeData")]
        public AddUpdateDeleteResponse UpdateEmployeeData(EmployeeRegistrationUpdateRequestDTOs EIDData)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            objRes = _service.UpdateEmployeeByEmployeeId(EIDData);
            return objRes;
        }
        [HttpGet("GetAllEmployeeForDropDwn")]
        public AddUpdateDeleteResponse GetAllEmployeeForDropDwn()
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            objRes = _service.GetAllEmployeeForDropDwn();
            return objRes;
        }
    }
}
