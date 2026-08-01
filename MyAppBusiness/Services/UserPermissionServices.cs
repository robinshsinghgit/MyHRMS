using Microsoft.EntityFrameworkCore;
using MyAppBusiness.DTOs;
using MyAppBusiness.DTOs.RequestModel;
using MyAppBusiness.DTOs.ResponseModel;
using MyAppBusiness.Interfaces;
using MyAppData.Context;
using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Services
{
    public class UserPermissionServices: IUserPermissionServices
    {
        private readonly AppDbContext _context;
        public UserPermissionServices(AppDbContext context)
        {
            _context = context;
        }
        public AddUpdateDeleteResponse AddUserMenuPermission(UserMenuPermissionRequestDTOs objReq)
        {
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();

            try
            {
                // Validation
                if (objReq == null)
                {
                    objRes.Status = false;
                    objRes.Message = "Request data is required.";
                    return objRes;
                }
                var a=objReq.MainMenuList.FirstOrDefault();

                if (a.UserId <= 0)
                {
                    objRes.Status = false;
                    objRes.Message = "Valid UserId is required.";
                    return objRes;
                }

                bool hasMainMenus = objReq.MainMenuList?.Any() == true;
                bool hasMenus = objReq.MenuList?.Any() == true;

                if (!hasMainMenus && !hasMenus)
                {
                    objRes.Status = false;
                    objRes.Message = "Please select at least one menu permission.";
                    return objRes;
                }

                using var transaction = _context.Database.BeginTransaction();

                _context.UserMenuPermissions.Where(x => x.UserId == a.UserId).ExecuteDelete();
                List<UserMenuPermission> permissions = new();

                if (hasMainMenus)
                {
                    permissions.AddRange(
                        objReq.MainMenuList.Select(x => new UserMenuPermission
                        {
                            UserId = a.UserId,
                            MainMenuId = x.MainMenuId,
                            IsActive = true
                        }));
                }

                if (hasMenus)
                {
                    permissions.AddRange(
                        objReq.MenuList.Select(x => new UserMenuPermission
                        {
                            UserId = a.UserId,
                            MainMenuId = x.MainMenuId,
                            MenuId = x.MenuId,
                            IsActive = true
                        }));
                }

                _context.UserMenuPermissions.AddRange(permissions);

                int result = _context.SaveChanges();

                transaction.Commit();

                objRes.Status = result > 0;
                objRes.Message = result > 0
                    ? "User menu permissions saved successfully."
                    : "No permissions were saved.";

                return objRes;
            }
            catch (Exception ex)
            {
                objRes.Status = false;
                objRes.Message = $"Error while saving permissions: {ex.Message}";
                return objRes;
            }
        }
        public AddUpdateDeleteResponse GetEmployeePermissions(int employeeId)
        {
            EmployeePermissionResponseDTO objResD = new EmployeePermissionResponseDTO();
            AddUpdateDeleteResponse objRes = new AddUpdateDeleteResponse();

            objResD.MainMenuList = _context.UserMenuPermissions.Where(x => x.UserId == employeeId && x.MenuId == null)
                .Select(x => new MainMenuPermissionDTO
                {
                    MainMenuId = (int)x.MainMenuId
                })
                .Distinct()
                .ToList();

            objResD.MenuList = _context.UserMenuPermissions.Where(x => x.UserId == employeeId && x.MenuId != null)
                .Select(x => new MenuPermissionDTO
                {
                    MenuId = x.MenuId.Value
                })
                .Distinct()
                .ToList();

            objRes.Data = objResD;
            objRes.Status = true;
            objRes.Message = "Data Found!!!";

            return objRes;
        }
    }
}
