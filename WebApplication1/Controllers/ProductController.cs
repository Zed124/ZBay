using Microsoft.AspNetCore.Mvc;
using WebApplication1.Classes;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private List<ProductModel> DataList = Globals.Products;

        public IActionResult Products()
        {
            var models = DataList;
            return View(models);
        }

        public IActionResult Edit(int id)
        {
            var model = DataList.FirstOrDefault(p => p.Product_ID == id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductModel model)
        {
            var product = DataList.FirstOrDefault(p => p.Product_ID == model.Product_ID);

            if (product != null)
            {
                product.Product_Name = model.Product_Name;
                product.Product_Type = model.Product_Type;
                product.Quantity = model.Quantity;
                product.Production_Date = model.Production_Date;
                product.Expiration_Date = model.Expiration_Date;
            }

            return RedirectToAction("Products");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = DataList.FirstOrDefault(p => p.Product_ID == id);

            if (product != null)
            {
                DataList.Remove(product);
            }

            return RedirectToAction("Products");
        }

        [HttpPost]
        public IActionResult AddProduct(ProductModel newProduct)
        {
            if (newProduct != null)
            {
                int nextId = Globals.Products.Any()
                    ? Globals.Products.Max(p => p.Product_ID) + 1
                    : 1;

                newProduct.Product_ID = nextId;

                Globals.Products.Add(newProduct);
            }

            return RedirectToAction("Products");
        }
    }
}