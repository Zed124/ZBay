using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class ProductCategoryController : BaseController
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductCategoryController(
            IProductCategoryService productCategoryService,
            IWebHostEnvironment webHostEnvironment)
        {
            _productCategoryService = productCategoryService;
            _webHostEnvironment = webHostEnvironment;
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
                .FirstOrDefault(p => p.CategoryName == model.CategoryName);

            if (existing != null)
            {
                ModelState.AddModelError("CategoryName", "Category already exists!");
                return View(model);
            }

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImageFile",
                        "Only JPG, JPEG, PNG and WEBP images are allowed.");

                    return View(model);
                }

                if (model.ImageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile",
                        "Image size cannot exceed 5 MB.");

                    return View(model);
                }

                string uploadsFolder = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    "categories");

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

                model.ImagePath = "/images/categories/" + fileName;
            }

            var category = model.ToEntity();
            _productCategoryService.Add(category);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var category = _productCategoryService.GetById(id.Value);

            if (category == null)
                return NotFound();

            var model = category.ToModel();

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductCategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = _productCategoryService.GetById(model.ID);

            if (category == null)
                return NotFound();

            var existing = _productCategoryService
                .GetAll()
                .FirstOrDefault(p => p.CategoryName == model.CategoryName && p.ID != model.ID);

            if (existing != null)
            {
                ModelState.AddModelError("CategoryName", "Category already exists!");
                return View(model);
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

                    return View(model);
                }

                // Validate file size
                if (model.ImageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile",
                        "Image size cannot exceed 5 MB.");

                    return View(model);
                }

                string uploadsFolder = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    "categories");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Delete old image
                if (!string.IsNullOrEmpty(category.ImagePath))
                {
                    string oldImage = Path.Combine(
                        Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                        "SharedImages",
                        category.ImagePath.TrimStart('/')
                            .Replace("/", Path.DirectorySeparatorChar.ToString()));

                    if (System.IO.File.Exists(oldImage))
                    {
                        System.IO.File.Delete(oldImage);
                    }
                }

                // Save new image
                string fileName = Guid.NewGuid() + extension;

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                model.ImagePath = "/images/categories/" + fileName;
            }
            else
            {
                // Keep existing image
                model.ImagePath = category.ImagePath;
            }

            category.UpdateFromModel(model);

            _productCategoryService.Update(category);

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var category = _productCategoryService.GetById(id.Value);

            if (category == null)
                return NotFound();

            if (!string.IsNullOrEmpty(category.ImagePath))
            {
                string imagePath = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    category.ImagePath.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _productCategoryService.Delete(category);

            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public IActionResult DeleteImage(int id)
        {
            var category = _productCategoryService.GetById(id);

            if (category == null)
                return NotFound();

            if (!string.IsNullOrEmpty(category.ImagePath))
            {
                string imagePath = Path.Combine(
                    Directory.GetParent(_webHostEnvironment.ContentRootPath)!.FullName,
                    "SharedImages",
                    category.ImagePath.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }

                category.ImagePath = null;

                _productCategoryService.Update(category);
            }

            return RedirectToAction("Edit", new { id });
        }
    }
}