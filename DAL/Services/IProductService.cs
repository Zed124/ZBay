using DAL.Entities;

public interface IProductService
{
    IQueryable<Product> GetAll();
    Product GetById(int id);
    bool Add(Product product);
    bool Update(Product product);
    bool Delete(int id);
}