using Microsoft.AspNetCore.Mvc;
using ConsoleApp1.Models.Repositories;

namespace ConsoleApp1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = ProductRepository.Products;

            return View(products);
        }
    }
}