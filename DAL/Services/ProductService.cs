using DAL;
using DAL.Entities;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services;

public class ProductService : BaseService, IProductService
{
    private readonly DbSet<Product> _table;

    public ProductService(AppDbContext context) : base(context)
    {
        _table = _context.Set<Product>();
    }

    public IQueryable<Product> GetAll()
    {
        return _table
            .Include(p => p.ProductCategory);
    }

    public Product GetById(int? id)
    {
        return _table.FirstOrDefault(p => p.ID == id);
    }

    public void Add(Product entity)
    {
        _table.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Product entity)
    {
        _context.SaveChanges();
    }

    public void Delete(Product entity)
    {
        _table.Remove(entity);
        _context.SaveChanges();
    }
}