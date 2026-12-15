using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.ResponseModelDTOs
{
    public class LayoutDetailResponseDTOs
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
        public string UserImage { get; set; }
    }
    public class LayoutMenuDetailResponseDTOs
    {
        public List<MainMenuDetailResponseDTOs> MainMenuList { get; set; }
        public List<MenuDetailResponseDTOs> MenuList { get; set; }
    }
    public class MainMenuDetailResponseDTOs
    {
        public int? MainMenuId { get; set; }
        public string MainMenuName { get; set; }
        public string MainMenuURL { get; set; }
        public string MainMenuIcon { get; set; }
        public int? DisplayOrder { get; set; }
    }
    public class MenuDetailResponseDTOs
    {
        public int? MenuId { get; set; }
        public int? MainMenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuURL { get; set; }
        public int? DisplayOrder { get; set; }
    }
}
