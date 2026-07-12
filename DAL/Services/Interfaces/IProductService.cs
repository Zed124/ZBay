using DAL.Entities;

namespace DAL.Services.Interfaces;

public interface IProductService : IBaseService<Product>
{
    IEnumerable<Product> GetByCategory(int categoryId);
    IEnumerable<Product> Search(string search);
} 