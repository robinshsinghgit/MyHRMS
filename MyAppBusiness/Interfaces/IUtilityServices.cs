using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Interfaces
{
    public interface IUtilityServices
    {
        string HashPassword(string password);
        string SaveBase64Image(string base64String);
    }
}
