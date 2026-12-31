using CourseDesk.Mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseDesk.Mvc.Controllers
{
    public class CoursesController : Controller
    {
        public static readonly List<Course> Courses = new()
        {
            new Course
            {
                Id=101,
                Name="ASP.NETCore MVC",
                Category="Web Development",
                Duration=5,
                Fee=5000

            },
             new Course
            {
                Id=102,
                Name="SQL Server",
                Category="Database",
                Duration=3,
                Fee=3000

            },
              new Course
            {
                Id=103,
                Name="Azure Devops",
                Category="Cloud",
                Duration=4,
                Fee=4500
              }

        };
        //public IActionResult Index()
        //{
        //    ViewBag.PortalName = "CourseDesk Training Portal";

        //    ViewData["Department"] = "Corporate Learning";

        //    return View(Courses);
        //}
        public IActionResult Index([FromQuery] string? search)
        {
            ViewBag.PortalName = "CourseDesk Training Portal";

            ViewData["Department"] = "Corporate Learning";

            ViewBag.search = search;
            var result = Courses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return View(result.ToList());
        }

        public IActionResult Details(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }

        //[HttpGet]
        public IActionResult Enroll(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }
            var enrollment = new EnrollmenInput
            {
                CourseId = course.Id,
                Seats = 1
            };
            ViewBag.CourseName = course.Name;
            return View(enrollment);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enroll(EnrollmenInput enrollment)
        {
            var course = Courses.FirstOrDefault(c => c.Id == enrollment.CourseId);

            if (course == null)
            {
                return NotFound();
            }
            ViewBag.CourseName = course.Name;
            if (!ModelState.IsValid)
            {
                return View(enrollment);
            }
            decimal totalFee = course.Fee * enrollment.Seats;
            TempData["SuccessMessage"] = $"Thank you, {enrollment.ParticipantName}."  +
                $" Your Request for {course.Name} was received." +
                $" otal Fee : {totalFee:N2}";
            return RedirectToAction(nameof(Index));
            //return Content($"Valid enrollment received for : {enrollment.ParticipantName}");
        }
    }
}
