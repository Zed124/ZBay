using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DAL.Entities;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Products()
        {
            var models = _context.Products.ToList();
            return View(models);
        }

        public IActionResult Edit(int id)
        {
            var model = _context.Products.FirstOrDefault(p => p.ID == id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Product model)
        {
            var product = _context.Products.FirstOrDefault(p => p.ID == model.ID);

            if (product != null)
            {
                product.Product_Name = model.Product_Name;
                product.Product_Type = model.Product_Type;
                product.Quantity = model.Quantity;
                product.Production_Date = model.Production_Date;
                product.Expiration_Date = model.Expiration_Date;

                _context.SaveChanges();
            }

            return RedirectToAction("Products");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ID == id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Products");
        }

        [HttpPost]
        public IActionResult AddProduct(Product newProduct)
        {
            if (newProduct != null)
            {
                _context.Products.Add(newProduct);
                _context.SaveChanges();
            }

            return RedirectToAction("Products");
        }
    }
}