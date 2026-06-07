using DAL.Entities;

public interface IProductService
{
    IQueryable<Product> GetAll();
    Product GetById(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(Product product);
}