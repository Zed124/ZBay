using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.DAL.Entities;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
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
                .Select(p => new ProductModel
                {
                    ID = p.ID,
                    ProductName = p.ProductName,
                    ProductType = p.ProductType,
                    Quantity = p.Quantity,
                    ProductionDate = p.ProductionDate,
                    ExpirationDate = p.ExpirationDate
                })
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
            var model = new ProductModel
            {
                ProductName = "Product"
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(ProductModel model)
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

            var product = new Product
            {
                ProductName = model.ProductName,
                ProductType = model.ProductType,
                Quantity = model.Quantity,
                ProductionDate = model.ProductionDate,
                ExpirationDate = model.ExpirationDate
            };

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

            var model = new ProductModel
            {
                ID = product.ID,
                ProductName = product.ProductName,
                ProductType = product.ProductType,
                Quantity = product.Quantity,
                ProductionDate = product.ProductionDate,
                ExpirationDate = product.ExpirationDate
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!model.ID.HasValue)
                return BadRequest();

            var product = _productService.GetById(model.ID.Value);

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

            product.ProductName = model.ProductName;
            product.ProductType = model.ProductType;
            product.Quantity = model.Quantity;
            product.ProductionDate = model.ProductionDate;
            product.ExpirationDate = model.ExpirationDate;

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