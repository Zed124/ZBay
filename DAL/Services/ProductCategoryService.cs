using DAL;
using DAL.Entities;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services;

public class ProductCategoryService : BaseService, IProductCategoryService
{
    private readonly DbSet<ProductCategory> _table;

    public ProductCategoryService(AppDbContext context) : base(context)
    {
        _table = _context.Set<ProductCategory>();
    }

    public IQueryable<ProductCategory> GetAll()
    {
        return _table;
    }

    public ProductCategory GetById(int? id)
    {
        return _table.FirstOrDefault(p => p.ID == id);
    }

    public void Add(ProductCategory entity)
    {
        _table.Add(entity);
        _context.SaveChanges();
    }

    public void Update(ProductCategory entity)
    {
        _table.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(ProductCategory entity)
    {
            _table.Remove(entity);
            _context.SaveChanges();
    }
}