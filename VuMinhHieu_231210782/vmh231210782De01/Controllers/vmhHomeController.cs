using Microsoft.AspNetCore.Mvc;

namespace vmhMsvDe01.Controllers
{
    public class vmhHomeController : Controller
    {
        public IActionResult vmhIndex()
        {
            ViewBag.vmhWelcome = "Chào mừng đến ứng dụng vmhMsvDe01";
            return View();
        }

        public IActionResult vmhContact()
        {
            ViewBag.vmhContactInfo = "Duong Van Hao - 221090088";
            return View();
        }

        public IActionResult vmhError()
        {
            return View();
        }
    }
}
