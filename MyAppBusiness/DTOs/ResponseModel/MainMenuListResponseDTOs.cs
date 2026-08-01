using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.DTOs.ResponseModel
{
    public class MainMenuListResponseDTOs
    {
        public int? UserId { get; set; }
        public int? MainMenuId { get; set; }
        public string MainMenuName { get; set; }
        public string MainMenuURL { get; set; }
        public string MainMenuIcon { get; set; }
    }
}
