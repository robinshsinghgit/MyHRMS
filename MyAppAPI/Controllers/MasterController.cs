using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelClassLibrary.RequestModelDTOs;
using MyAppBusiness.Interfaces;

namespace MyAppAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMasterBusinessServices _MasterServices;  
        public MasterController(IMasterBusinessServices MasterServices)
        {
            _MasterServices = MasterServices;
        }
        [HttpGet("GetDepartmentList")]
        public AddUpdateDeleteResponse GetDepartmentList()
        {
            AddUpdateDeleteResponse objRes= _MasterServices.GetDepartmentList();
            return objRes;
        }
        [HttpGet("GetDesignationByDepartmentList")]
        public AddUpdateDeleteResponse GetDesignationByDepartmentList(int? DepartId)
        {
            AddUpdateDeleteResponse objRes = _MasterServices.GetDesignationByDepartmentList(DepartId);
            return objRes;
        }
        [HttpGet("GetCountryList")]
        public AddUpdateDeleteResponse GetCountryList()
        {
            AddUpdateDeleteResponse objRes = _MasterServices.GetCountryList();
            return objRes;
        }
        [HttpGet("GetStateByCountryList")]
        public AddUpdateDeleteResponse GetStateByCountryList(int? CId)
        {
            AddUpdateDeleteResponse objRes = _MasterServices.GetStateByCountryList(CId);
            return objRes;
        }
        [HttpGet("GetCityByStateList")]
        public AddUpdateDeleteResponse GetCityByStateList(int? SId)
        {
            AddUpdateDeleteResponse objRes = _MasterServices.GetCityByStateList(SId);
            return objRes;
        }
    }
}
