using Microsoft.AspNetCore.Mvc;
using DAL.Services;
using DAL.Services.Interfaces;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(int page = 1)
        {
            int pageSize = 12;

            var products = _productService.GetAll();

            int totalProducts = products.Count();

            var pagedProducts = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages =
                (int)Math.Ceiling(totalProducts / (double)pageSize);

            return View(pagedProducts);
        }

        [HttpGet]
        public IActionResult GetProducts(int page = 1)
        {
            int pageSize = 12;

            var products = _productService.GetAll();

            int totalProducts = products.Count();

            var pagedProducts = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new
                {
                    p.ID,
                    p.ProductName,
                    p.ProductType,
                    p.Quantity,
                    CategoryName = p.ProductCategory.CategoryName
                })
                .ToList();

            int totalPages =
                (int)Math.Ceiling(totalProducts / (double)pageSize);

            return Json(new
            {
                products = pagedProducts,
                currentPage = page,
                totalPages
            });
        }

        public IActionResult Details(int id)
        {
            var product = _productService.GetAll()
                .FirstOrDefault(p => p.ID == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}