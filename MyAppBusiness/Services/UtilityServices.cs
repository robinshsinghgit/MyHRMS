using MyAppBusiness.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyAppBusiness.Services
{
    public class UtilityServices: IUtilityServices
    {
        public string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
        public string SaveBase64Image(string base64String)
        {
            if (string.IsNullOrEmpty(base64String))
                return null;

            var base64Data = base64String.Split(',')[1];
            byte[] bytes = Convert.FromBase64String(base64Data);

            string fileName = Guid.NewGuid() + ".png";

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmployeeImages");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            File.WriteAllBytes(filePath, bytes);

            return "/EmployeeImages/" + fileName;
        }
    }
}
