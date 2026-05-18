using DAL.Entities;

public interface IProductCategoryService
{
    IQueryable<ProductCategory> GetAll();
    ProductCategory GetById(int id);
    bool Add(ProductCategory product);
    bool Update(ProductCategory product);
    bool Delete(int id);
}