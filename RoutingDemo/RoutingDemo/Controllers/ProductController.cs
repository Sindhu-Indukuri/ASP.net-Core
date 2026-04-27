using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers
{

    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return Content("All Products");
        }

        public IActionResult Add()
        {
            return Content("Add Product Page");
        }

        public IActionResult Edit(int id)
        {
            return Content("Edit Product: " + id);
        }

        public IActionResult Details(int id)
        {
            return Content("Product Details: " + id);
        }
    }
}