using Azure.Core;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ModelClassLibrary.RequestModelDTOs;
using ModelClassLibrary.ResponseModelDTOs;
using MyAppBusiness.Interfaces;
using MyAppData.Context;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Services
{
    public class UserServices : IUserServices
    {
        private readonly AppDbContext _context;
        private readonly IUtilityServices _utilityServices;
        private readonly IConfiguration _configuration;
        public UserServices(AppDbContext context, IUtilityServices utilityServices, IConfiguration configuration)
        {
            _context = context;
            _utilityServices = utilityServices;
            _configuration = configuration;
        }
        public AddUpdateDeleteResponse Login(LoginRequestModelDTOs objreq)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();

            try
            {
                #region Validation

                if (objreq == null)
                {
                    objRes.Status = false;
                    objRes.Message = "Invalid Request.";
                    return objRes;
                }

                if (string.IsNullOrWhiteSpace(objreq.UserId))
                {
                    objRes.Status = false;
                    objRes.Message = "UserId is required.";
                    return objRes;
                }

                if (string.IsNullOrWhiteSpace(objreq.Password))
                {
                    objRes.Status = false;
                    objRes.Message = "Password is required.";
                    return objRes;
                }

                #endregion

                #region Hash Password

                var hash = _utilityServices.HashPassword(objreq.Password);

                #endregion

                #region Get User

                var user = _context.EmployeeRegistrations.FirstOrDefault(x =>x.Username == objreq.UserId && x.PasswordHash == hash && x.IsActive == true);

                if (user == null)
                {
                    objRes.Status = false;
                    objRes.Message = "Invalid UserId or Password.";
                    return objRes;
                }

                #endregion

                #region JWT Configuration

                var jwtSection = _configuration.GetSection("Jwt");
                string secretKey = jwtSection["Key"];
                string issuer = jwtSection["Issuer"];
                string audience = jwtSection["Audience"];

                if (string.IsNullOrWhiteSpace(secretKey))
                {
                    objRes.Status = false;
                    objRes.Message = "JWT Key is missing.";
                    return objRes;
                }
                int lifetime = int.TryParse( jwtSection["TokenLifetimeMinutes"],out var lt) ? lt: 120;

                #endregion

                #region Claims

                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub,
                user.Username?.ToString() ?? string.Empty),

            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new Claim(ClaimTypes.NameIdentifier,
                user.Username?.ToString() ?? string.Empty),

            new Claim(ClaimTypes.Name,
                user.Username ?? string.Empty),

            new Claim(ClaimTypes.Email,
                user.Email ?? string.Empty),

            new Claim(ClaimTypes.Role,
                user.Designation?.ToString() ?? string.Empty),
            new Claim(ClaimTypes.GivenName,
                user.FirstName?.ToString() ?? string.Empty)
        };

                #endregion

                #region Generate Token

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(lifetime),
                    signingCredentials: new SigningCredentials(
                        key,
                        SecurityAlgorithms.HmacSha256));

                string jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

                #endregion

                #region Response

                LoginResponseDTOs objLRes = new LoginResponseDTOs
                {
                    Token = jwtToken,
                    Email = user.Email,
                    ExpiresAtUtc = token.ValidTo,
                    UserId = user.Username
                };

                objRes.Status = true;
                objRes.Message = "Login Successfully.";
                objRes.Data = objLRes;

                #endregion
            }
            catch (Exception ex)
            {
                objRes.Status = false;
                objRes.Message = "Internal Server Error";
            }

            return objRes;
        }
        public AddUpdateDeleteResponse Login_old(LoginRequestModelDTOs objreq)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();
            LoginResponseDTOs objLRes = new LoginResponseDTOs();
            try
            {
                var hash = _utilityServices.HashPassword(objreq.Password);
                var user = _context.EmployeeRegistrations.Where(x => x.Username == objreq.UserId && x.PasswordHash == hash && x.IsActive == true).FirstOrDefault();
                if (user is null) return null;

                var jwtSection = _configuration.GetSection("Jwt");
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.")));
                var lifetime = int.TryParse(jwtSection["TokenLifetimeMinutes"], out var lt) ? lt : 120;
                var jti = Guid.NewGuid().ToString();

                var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, jti),
            new Claim(ClaimTypes.NameIdentifier, user.Username.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Designation.ToString()?? string.Empty)
        };
                var token = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(lifetime),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

                objLRes.Token = new JwtSecurityTokenHandler().WriteToken(token);
                objLRes.Email = user.Email;
                objLRes.ExpiresAtUtc = token.ValidTo;
                objLRes.UserId = user.Username;

                return objRes;
            }
            catch (Exception ex)
            {
                return objRes;
            }

        }
        public AddUpdateDeleteResponse LayoutDetail(LayoutDetailRequestDTOs objreq)
        {
            AddUpdateDeleteResponse objRes=new AddUpdateDeleteResponse();
            LayoutDetailResponseDTOs objResData=new LayoutDetailResponseDTOs ();
            var UserDetail=_context.EmployeeRegistrations.Where(x=>x.Username== objreq.UserId).FirstOrDefault();
            if (UserDetail != null)
            {
                objResData.UserName = UserDetail.FirstName + " " + UserDetail.LastName;
                objResData.UserId = UserDetail.Username;
                objResData.UserImage = UserDetail.ProfileImage;

                objRes.Data=objResData;
                objRes.Status = true;
                objRes.Message = "Data Found !!!";
            }
            return objRes;
        }
        public AddUpdateDeleteResponse MenuList(LayoutDetailRequestDTOs objreq)
        {
            var response = new AddUpdateDeleteResponse();
            var data = new LayoutMenuDetailResponseDTOs();

            if (objreq == null || string.IsNullOrWhiteSpace(objreq.UserId))
            {
                response.Status = false;
                response.Message = "Invalid Request";
                return response;
            }

            var user = _context.EmployeeRegistrations.FirstOrDefault(x => x.Username == objreq.UserId);

            if (user == null)
            {
                response.Status = false;
                response.Message = "User Not Found";
                return response;
            }

            var permissions = _context.UserMenuPermissions.Where(x => x.UserId == user.EmployeeId).ToList();

            if (!permissions.Any())
            {
                response.Status = false;
                response.Message = "No Menu Permission Found";
                return response;
            }

            var mainMenuIds = permissions.Where(x => x.MainMenuId != null).Select(x => x.MainMenuId).Distinct().ToList();

            var menuIds = permissions.Where(x => x.MenuId != null).Select(x => x.MenuId).Distinct().ToList();

            var mainMenus = _context.MstMainMenus.Where(x => mainMenuIds.Contains(x.MainMenuId)).ToList();

            var menus = _context.MstMenus.Where(x => menuIds.Contains(x.MenuId)).ToList();

            data.MainMenuList = mainMenus.Select(x => new MainMenuDetailResponseDTOs
            {
                MainMenuId = x.MainMenuId,
                MainMenuName = x.MenuName,
                MainMenuURL = x.MenuUrl,
                MainMenuIcon = x.Icon,
                DisplayOrder = x.DisplayOrder
            }).OrderBy(x => x.DisplayOrder).ToList();

            data.MenuList = menus.Select(x => new MenuDetailResponseDTOs
            {
                MenuId = x.MenuId,
                MenuName = x.SubMenuName,
                MenuURL = x.MenuUrl,
                MainMenuId = x.MainMenuId,
                DisplayOrder = x.DisplayOrder
            }).OrderBy(x => x.DisplayOrder).ToList();

            response.Status = true;
            response.Message = "Data Found";
            response.Data = data;

            return response;
        }
    }
}
