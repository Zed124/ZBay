using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.DAL.Entities;
using WebApplication1.Mappings;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetData([FromBody] GridTableModel model)
        {
            var query = _productService.GetAll();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                query = query.Where(p =>
                    p.ProductName.Contains(model.Search));
            }

            if (!string.IsNullOrWhiteSpace(model.ColumnName))
            {
                query = model.IsAsc
                    ? query.OrderBy(p => EF.Property<object>(p, model.ColumnName))
                    : query.OrderByDescending(p => EF.Property<object>(p, model.ColumnName));
            }
            else
            {
                query = query.OrderBy(p => p.ID);
            }

            int totalProducts = query.Count();

            var products = query
                .Skip((model.Page - 1) * model.PageSize)
                .Take(model.PageSize)
                .ToList()
                .Select(x => x.ToViewModel())
                .ToList();

            int totalPages = (int)Math.Ceiling(
                (double)totalProducts / model.PageSize);

            return Json(new
            {
                data = products,
                totalPages = totalPages
            });
        }

        public IActionResult Add()
        {
            var model = new ProductViewModel
            {
                ProductName = "Product"
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(ProductViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = _productService
                .GetAll()
                .Where(x => x.ID > 5)
                .FirstOrDefault(p => p.ProductName == model.ProductName);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                return View(model);
            }

            var product = model.ToEntity();

            bool result = _productService.Add(product);
            if (result == false)
            {
                // 
                return View(model);
            }
            // 
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var product = _productService.GetById(id.Value);

            if (product == null)
                return NotFound();

            var model = product.ToViewModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var product = _productService.GetById(model.ID);

            if (product == null)
                return NotFound();

            var existing = _productService
                .GetAll()
                .FirstOrDefault(p => p.ProductName == model.ProductName && p.ID != model.ID);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                return View(model);
            }

            product.UpdateFromViewModel(model);

            _productService.Update(product);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            bool result = _productService.Delete(id.Value);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }
    }
}