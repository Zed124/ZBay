using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using DAL.Services.Interfaces;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IProductCategoryService _productCategoryService;

        public ProductController(IProductService productService
            , IProductCategoryService productCategoryService)
        {
            _productService = productService;
            _productCategoryService = productCategoryService;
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
                .Select(x => x.ToModel())
                .ToList();

            int totalPages = (int)Math.Ceiling((double)totalProducts / model.PageSize);

            return Json(new
            {
                data = products,
                totalPages = totalPages
            });
        }
        public IActionResult Add()
        {
            ViewBag.ProductCategories = _productCategoryService.GetAll()
                .Select(c => new SelectListItem
                {
                    Value = c.ID.ToString(),
                    Text = c.CategoryName
                })
                .ToList();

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
            {
                LoadCategories();
                return View(model);
            }

            var existing = _productService
                .GetAll()
                .Where(x => x.ID > 5)
                .FirstOrDefault(p => p.ProductName == model.ProductName);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                LoadCategories();
                return View(model);
            }

            if (model.IsFeatured)
            {
                int featuredCount = _productService
                    .GetAll()
                    .Count(p => p.IsFeatured);

                if (featuredCount >= 6)
                {
                    ModelState.AddModelError("IsFeatured",
                        "Only 6 featured products are allowed.");

                    ViewBag.ProductCategories = _productCategoryService.GetAll()
                        .Select(c => new SelectListItem
                        {
                            Value = c.ID.ToString(),
                            Text = c.CategoryName
                        })
                        .ToList();

                    return View(model);
                }
            }

            var product = model.ToEntity();
            _productService.Add(product);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var product = _productService.GetById(id.Value);

            if (product == null)
                return NotFound();

            ViewBag.ProductCategories = _productCategoryService.GetAll()
                .Select(c => new SelectListItem
                {
                    Value = c.ID.ToString(),
                    Text = c.CategoryName
                })
                .ToList();

            var model = product.ToModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(model);
            }

            var product = _productService.GetById(model.ID);

            if (product == null)
                return NotFound();

            var existing = _productService
                .GetAll()
                .FirstOrDefault(p => p.ProductName == model.ProductName && p.ID != model.ID);

            if (existing != null)
            {
                ModelState.AddModelError("ProductName", "Product already exists!");
                LoadCategories();
                return View(model);
            }

            if (model.IsFeatured)
            {
                int featuredCount = _productService
                    .GetAll()
                    .Count(p => p.IsFeatured && p.ID != model.ID);

                if (featuredCount >= 6)
                {
                    ModelState.AddModelError("IsFeatured",
                        "Only 6 featured products are allowed.");

                    ViewBag.ProductCategories = _productCategoryService.GetAll()
                        .Select(c => new SelectListItem
                        {
                            Value = c.ID.ToString(),
                            Text = c.CategoryName
                        })
                        .ToList();

                    LoadCategories();
                    return View(model);
                }
            }

            product.UpdateFromModel(model);

            _productService.Update(product);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var product = _productService.GetById(id.Value);

            if (product == null)
                return NotFound();

            _productService.Delete(product);

            return RedirectToAction("Index");
        }

        private void LoadCategories()
        {
            ViewBag.ProductCategories = _productCategoryService.GetAll()
                .Select(c => new SelectListItem
                {
                    Value = c.ID.ToString(),
                    Text = c.CategoryName
                })
                .ToList();
        }
    }

}