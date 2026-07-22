using DAL.Entities;
using DAL.Services;
using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(int page = 1, int? categoryId = null, string? search = null)
        {
            int pageSize = 12;

            var products = categoryId.HasValue
            ? _productService.GetByCategory(categoryId.Value)
            : _productService.GetAll();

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
        public IActionResult GetProducts(int page = 1, int? categoryId = null, string? search = null)
        {
            Console.WriteLine($"CategoryId = {categoryId}");
            int pageSize = 12;

            IEnumerable<Product> products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = _productService.Search(search);
            }
            else if (categoryId.HasValue)
            {
                products = _productService.GetByCategory(categoryId.Value);
            }
            else
            {
                products = _productService.GetAll();
            }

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
                    CategoryName = p.ProductCategory.CategoryName,
                    ImagePath = p.ImagePath,
                    Price = p.Price,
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