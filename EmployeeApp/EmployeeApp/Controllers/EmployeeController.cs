using EmployeeApp.Models;
using EmployeeApp.Services;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeApp.Controllers
{
    public class EmployeeController:Controller
    {

        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ViewEmployees()
        {
            var data = _service.GetAllEmployees();
            return View(data);

        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _service.AddEmployee(emp);
            ModelState.Clear();
            return View();
        }

    }
}
