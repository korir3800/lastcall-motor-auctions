using Microsoft.AspNetCore.Mvc;

namespace YourProjectName.Controllers
{
    public class AuctionController : Controller
    {
        public IActionResult Browse()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewBag.VehicleId = id;
            return View();
        }
    }
}
