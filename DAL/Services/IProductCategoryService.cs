using DAL.Entities;

public interface IProductCategoryService
{
    IQueryable<ProductCategory> GetAll();
    ProductCategory GetById(int id);
    void Add(ProductCategory product);
    void Update(ProductCategory product);
    void Delete(int id);
}