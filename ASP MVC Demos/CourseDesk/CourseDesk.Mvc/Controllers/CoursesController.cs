using Microsoft.AspNetCore.Mvc;

namespace CourseDesk.Mvc.Controllers
{
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.PortalName = "CourseDesk Training Portal";
            ViewBag.AvailableCourses = 3;
            ViewData["Department"] = "Corporate Learning";
            ViewData["Message"] = "Upgrade your technical skills";
            return View();
        }
    }
}
