using Microsoft.AspNetCore.Mvc;

namespace MyAppWeb.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
