using MyAppBusiness.DTOs.ResponseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.DTOs.RequestModel
{
    public class UserMenuPermissionRequestDTOs
    {
        public List<MainMenuListRequestDTOs> MainMenuList { get; set; }
        public List<MenuListRequestDTOs> MenuList { get; set; }
    }

    public class MainMenuListRequestDTOs
    {
        public int UserId { get; set; }
        public int MainMenuId { get; set; }
    }

    public class MenuListRequestDTOs
    {
        public int UserId { get; set; }
        public int MainMenuId { get; set; }
        public int MenuId { get; set; }
    }
    
}
