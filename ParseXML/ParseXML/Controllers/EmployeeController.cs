using Microsoft.AspNetCore.Mvc;
using ParseXML.Models;

namespace ParseXML.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpPost]
        public IActionResult Create([FromBody] Employee emp)
        {
            return Ok($"Received: {emp.Name}, Salary: {emp.Salary}");
        }

        [HttpGet]
        public IActionResult Get()
        {
            var emp = new Employee
            {
                Id = 2,
                Name = "deepthi",
                Salary = 50000
            };

            return Ok(emp);
        }
    }
}
