using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ProductCategoryController : Controller
    {
        private readonly IProductCategoryService _productCategoryService;

        public ProductCategoryController(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetData(GridTableModel model)
        {
            var query = _productCategoryService.GetAll();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                query = query.Where(p =>
                    p.CategoryName.Contains(model.Search));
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
                .Select(x => x.ToModel())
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
            var model = new ProductCategoryViewModel
            {
                CategoryName = "Category"
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(ProductCategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = _productCategoryService
                .GetAll()
                .Where(x => x.ID > 5)
                .FirstOrDefault(p => p.CategoryName == model.CategoryName);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                return View(model);
            }

            var product = model.ToEntity();

            bool result = _productCategoryService.Add(product);
            if (result == false)
            {
                return View(model);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var product = _productCategoryService.GetById(id.Value);

            if (product == null)
                return NotFound();

            var model = product.ToModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductCategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var product = _productCategoryService.GetById(model.ID);

            if (product == null)
                return NotFound();

            var existing = _productCategoryService
                .GetAll()
                .FirstOrDefault(p => p.CategoryName == model.CategoryName && p.ID != model.ID);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                return View(model);
            }

            product.UpdateFromModel(model);

            _productCategoryService.Update(product);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            bool result = _productCategoryService.Delete(id.Value);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }
    }
}