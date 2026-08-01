using Microsoft.AspNetCore.Mvc;

namespace MyAppWeb.Controllers
{
    public class UserManagementController : Controller
    {
        public IActionResult UserPermission()
        {
            return View();
        }
    }
}
