using Microsoft.AspNetCore.Mvc;

namespace MyAppWeb.Controllers
{
    public class EmployeeRegistrationController : Controller
    {
        public IActionResult AddEmployee()
        {
            return View();
        }
        public IActionResult EmployeeRegistration()
        {
            return View();
        }
        public IActionResult PersonalInfo()
        {
            return View();
        }

        public IActionResult EmploymentInfo()
        {
            return View();
        }
        public IActionResult SalaryInfo()
        {
            return View();
        }
        public IActionResult BankInfo()
        {
            return View();
        }
        public IActionResult AllEmployee()
        {
            return View();
        }
        public IActionResult EmployeeProfile()
        {
            return View();
        }
    }
}
