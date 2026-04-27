using System;
using Microsoft.AspNetCore.Mvc;

namespace ActionResults.Controllers
{
    public class DemoController : Controller
    {
        public ViewResult Index()
        {
            return View();
        }
        public ContentResult ContentDemo()
        {
            return Content("Hello World");
        }
        public JsonResult JsonDemo()
        {
            var data = new { Name = "sindhu", Age = 20 };
            return Json(data);
        }
        public FileResult FileDemo()
        {
            var fileBytes = System.IO.File.ReadAllBytes("wwwroot/sample.pdf");
            return File(fileBytes, "application/pdf", "sample.pdf");
        }
        public RedirectResult RedirectDemo()
        {
            return Redirect("https://www.google.com");
        }
        public RedirectToActionResult RedirectToActionDemo()
        {
            return RedirectToAction("Index", "Home");
        }

    }
}
