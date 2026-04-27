using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Filters.Filter;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Filters.Controllers
{
    [LoggingFilter]
    [FakeAuthFilter]
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Console.WriteLine("Inside Index Action");

            return Content("🎓 Student Index Page");
        }

        public IActionResult ErrorTest()
        {
            throw new Exception("Test exception");

        }
    }
}
