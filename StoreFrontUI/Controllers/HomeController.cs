using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetFeaturedProducts()
        {
            var products = _productService.GetAll()
                .Where(p => p.IsFeatured)
                .Take(6)
                .Select(p => new
                {
                    p.ID,
                    p.ProductName,
                    CategoryName = p.ProductCategory.CategoryName
                })
                .ToList();

            return Json(products);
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
