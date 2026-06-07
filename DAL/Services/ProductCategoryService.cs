using DAL;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

public class ProductCategoryService : IProductCategoryService
{
    private readonly AppDbContext _context;
    private readonly DbSet<ProductCategory> _table;

    public ProductCategoryService(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<ProductCategory>();
    }

    public IQueryable<ProductCategory> GetAll()
    {
        return _table;
    }

    public ProductCategory GetById(int id)
    {
        return _table.FirstOrDefault(p => p.ID == id);
    }

    public void Add(ProductCategory product)
    {
        _table.Add(product);
        _context.SaveChanges();
    }

    public void Update(ProductCategory product)
    {
        _table.Update(product);
        _context.SaveChanges();


    }

    public void Delete(int id)
    {
        var product = _table.FirstOrDefault(p => p.ID == id);
        if (product != null)
        {
            _table.Remove(product);
            _context.SaveChanges();
        }
    }
}