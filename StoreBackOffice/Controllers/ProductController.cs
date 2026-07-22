using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using DAL.Services.Interfaces;

namespace WebApplication1.Controllers
{
    public class ProductController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IProductService productService, IProductCategoryService productCategoryService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _productCategoryService = productCategoryService;
            _webHostEnvironment = webHostEnvironment;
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
            LoadCategories();

            var model = new ProductViewModel
            {
                ProductName = "Product"
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Add(ProductViewModel model)
        {
            LoadCategories();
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

                    LoadCategories();

                    return View(model);
                }
            }

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Validate file extension
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImageFile",
                        "Only JPG, JPEG, PNG and WEBP images are allowed.");

                    LoadCategories();
                    return View(model);
                }

                // Validate file size (5 MB)
                if (model.ImageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile",
                        "Image size cannot exceed 5 MB.");

                    LoadCategories();
                    return View(model);
                }

                string uploadsFolder = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    "products");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName = Guid.NewGuid() + extension;

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                model.ImagePath = "/images/products/" + fileName;
            }

            var product = model.ToEntity();
            _productService.Add(product);

            TempData["ToastMessage"] = "Product added successfully!";
            TempData["ToastType"] = "success";

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var product = _productService.GetById(id.Value);

            if (product == null)
                return NotFound();

            LoadCategories();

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

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // Validate file extension
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImageFile",
                        "Only JPG, JPEG, PNG and WEBP images are allowed.");

                    LoadCategories();
                    return View(model);
                }

                // Validate file size
                if (model.ImageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile",
                        "Image size cannot exceed 5 MB.");

                    LoadCategories();
                    return View(model);
                }

                string uploadsFolder = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    "products");

                // Delete the old image if there is one
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    string oldImage = Path.Combine(
                        Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                        "SharedImages",
                        product.ImagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                    if (System.IO.File.Exists(oldImage))
                    {
                        System.IO.File.Delete(oldImage);
                    }
                }

                // Save the new image
                string fileName = Guid.NewGuid() + extension;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                model.ImagePath = "/images/products/" + fileName;
            }
            else
            {
                // No new image selected, keep the existing one
                model.ImagePath = product.ImagePath;
            }

            product.UpdateFromModel(model);

            _productService.Update(product);

            TempData["ToastMessage"] = "Product updated successfully!";
            TempData["ToastType"] = "warning";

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

            TempData["ToastMessage"] = "Product deleted successfully!";
            TempData["ToastType"] = "danger";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DeleteImage(int id)
        {
            var product = _productService.GetById(id);

            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                string imagePath = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    product.ImagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }

                product.ImagePath = null;

                _productService.Update(product);
            }

            TempData["ToastMessage"] = "Product image removed successfully!";
            TempData["ToastType"] = "warning";

            return RedirectToAction("Edit", new { id });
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