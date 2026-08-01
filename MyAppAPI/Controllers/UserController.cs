using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using MyAppBusiness.Interfaces;
using System.Security.Claims;

namespace MyAppAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;
       
        public UserController(IUserServices userServices)
        {
             _userServices = userServices;
           
        }
        [HttpGet("GetdataLayout")]
        public AddUpdateDeleteResponse GetdataLayout()
        {
            LayoutDetailRequestDTOs objreq=new LayoutDetailRequestDTOs();
            //var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            //var UserFName = User.FindFirst(ClaimTypes.GivenName)?.Value;
            AddUpdateDeleteResponse objRes=new AddUpdateDeleteResponse();
            objreq.UserId = userName;
            objreq.DesignationId = role;
            objRes=_userServices.LayoutDetail(objreq);
            return objRes;
        }
    }
}
