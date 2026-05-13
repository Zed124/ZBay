using WebApplication1.DAL.Entities;
using WebApplication1.ViewModels;

namespace WebApplication1.Mappings
{
    public static class ProductMapping
    {
        public static ProductViewModel ToViewModel(this Product product)
        {
            return new ProductViewModel
            {
                ID = product.ID,
                ProductName = product.ProductName,
                ProductType = product.ProductType,
                Quantity = product.Quantity,
                ProductionDate = product.ProductionDate,
                ExpirationDate = product.ExpirationDate
    };
        }
        public static Product ToEntity(this ProductViewModel model)
        {
            return new Product
            {
                ID = model.ID,
                ProductName = model.ProductName,
                ProductType = model.ProductType,
                Quantity = model.Quantity,
                ProductionDate = model.ProductionDate,
                ExpirationDate = model.ExpirationDate
            };
        }
        public static void UpdateFromViewModel(this Product product, ProductViewModel model)
        {
            product.ProductName = model.ProductName;
            product.ProductType = model.ProductType;
            product.Quantity = model.Quantity;
            product.ProductionDate = model.ProductionDate;
            product.ExpirationDate = model.ExpirationDate;
        }
    }
}