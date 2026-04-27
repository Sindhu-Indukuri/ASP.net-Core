using Microsoft.AspNetCore.Mvc;
using RoutingDemo.Models;

namespace RoutingDemo.Controllers
{
    [Route("students")]
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>()
    {
        new Student { Id = 1, Name = "Sindhu", Age = 22 },
        new Student { Id = 2, Name = "Ravi", Age = 23 }
    };

        // GET: /students
        [HttpGet("")]
        public IActionResult Index()
        {
            return View(students);
        }

        // GET: /students/add
        [HttpGet("add")]
        public IActionResult Add()
        {
            return View();
        }

        // POST: /students/add
        [HttpPost("add")]
        public IActionResult Add(Student s)
        {
            s.Id = students.Count + 1;
            students.Add(s);
            return RedirectToAction("Index");
        }

        // GET: /students/details/1
        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            return View(student);
        }

        // GET: /students/edit/1
        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            return View(student);
        }

        // POST: /students/edit/1
        [HttpPost("edit/{id}")]
        public IActionResult Edit(int id, Student updated)
        {
            var student = students.FirstOrDefault(x => x.Id == id);

            student.Name = updated.Name;
            student.Age = updated.Age;

            return RedirectToAction("Index");
        }
    }
}
