using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.ResponseModelDTOs
{
    public class UserPermissionResponseDTOs
    {
        public List<EmployeeRegistration> EmpList { get; set; }
        public List<MainMenuListResponseDTOs> MainMenuList { get; set; }
        public List<MenuListResponseDTOs> MenuList { get; set; }
    }
    public class EmployeePermissionResponseDTO
    {
        public List<MainMenuPermissionDTO> MainMenuList { get; set; }
        public List<MenuPermissionDTO> MenuList { get; set; }
    }
    public class MainMenuPermissionDTO
    {
        public int MainMenuId { get; set; }
    }
    public class MenuPermissionDTO
    {
        public int MenuId { get; set; }
    }
}
