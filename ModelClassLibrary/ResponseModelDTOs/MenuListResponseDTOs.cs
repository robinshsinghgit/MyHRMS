using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClassLibrary.ResponseModelDTOs
{
    public class MenuListResponseDTOs
    {
        public int? UserId { get; set; }
        public int? MenuId { get; set; }
        public int? MainMenuId { get; set; }
        public string MenuName { get; set; }
        public string MenuURL { get; set; }
    }
}
