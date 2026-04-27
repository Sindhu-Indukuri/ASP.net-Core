using EntityFramework2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EntityFramework2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public StudentsController(SchoolDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Students.AsNoTracking().ToList());
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _context.Students.AsNoTracking().FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (student == null)
                return BadRequest("Invalid data");

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var existing = _context.Students.FirstOrDefault(s => s.Id == id);

            if (existing == null)
                return NotFound();

            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Course = student.Course;

            _context.SaveChanges();

            return Ok(existing);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();

            return Ok("Deleted Successfully");
        }
    }

}