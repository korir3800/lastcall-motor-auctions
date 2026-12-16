using Microsoft.AspNetCore.Mvc;

namespace YourProjectName.Controllers
{
    public class SellerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
