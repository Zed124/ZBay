using WebApplication1.DAL.Entities;
using WebApplication1.Models;

public interface IProductService
{
    IQueryable<Product> GetAll();
    Product GetById(int id);
    bool Add(Product product);
    bool Update(Product product);
    bool Delete(int id);
}