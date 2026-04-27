using Microsoft.AspNetCore.Mvc;
using Rupee_Dollar.Extensions;
using Rupee_Dollar.Models;
using System.Diagnostics;

namespace Rupee_Dollar.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CurrencyModel());
        }
        [HttpPost]
        public IActionResult Index(CurrencyModel model)
        {
            if (model.USD > 0)
            {
                model.INR = model.USD.ToINR();
            }

            return View(model);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
