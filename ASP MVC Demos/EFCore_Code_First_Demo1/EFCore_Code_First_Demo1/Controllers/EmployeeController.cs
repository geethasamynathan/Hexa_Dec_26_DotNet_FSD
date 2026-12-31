using Microsoft.AspNetCore.Mvc;
using EFCore_Code_First_Demo1.Models;
using EFCore_Code_First_Demo1.Services;
    
namespace EFCore_Code_First_Demo1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            var employees = _service.GetAll();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Email,Department,Salary")] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }
            if(!_service.Create(employee))
            {
                ModelState.AddModelError(nameof(Employee.Email), "This email address already exists.");
                return View(employee);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
