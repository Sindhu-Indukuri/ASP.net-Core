using EntityFramework1.Models;
using EntityFramework1.Services;
using Microsoft.AspNetCore.Mvc;

namespace EntityFramework1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp = _service.GetById(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            return Ok(_service.Create(emp));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee emp)
        {
            if (!_service.Update(id, emp)) return NotFound();
            return Ok("Updated");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id)) return NotFound();
            return Ok("Deleted");
        }
    }
}