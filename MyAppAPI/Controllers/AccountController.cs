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
    public class AccountController : ControllerBase
    {
        private readonly IUserServices _userServices;
        public AccountController(IUserServices userServices)
        {
            _userServices = userServices;
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public AddUpdateDeleteResponse Login(LoginRequestModelDTOs objreq)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            objRes = _userServices.Login(objreq);
            return objRes;
        }
    }
}
