using Microsoft.AspNetCore.Mvc;

namespace MyAppWeb.Controllers
{
    public class EmployeeRegistrationController : Controller
    {
        public IActionResult AddEmployee()
        {
            return View();
        }
        public IActionResult AllEmployee()
        {
            return View();
        }
    }
}
