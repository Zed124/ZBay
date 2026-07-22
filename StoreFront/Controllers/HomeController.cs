using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IProductCategoryService _productCategoryService;

        public HomeController(IProductService productService, IProductCategoryService productCategoryService)
        {
            _productService = productService;
            _productCategoryService = productCategoryService;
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
                    CategoryName = p.ProductCategory.CategoryName,
                    ImagePath = p.ImagePath
                })
                .ToList();

            return Json(products);
        }
        
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _productCategoryService.GetAll()
                .Select(c => new
                {
                    c.ID,
                    c.CategoryName,
                    c.ImagePath
                })
                .ToList();

            return Json(categories);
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
