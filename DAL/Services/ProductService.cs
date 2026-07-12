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
        return _table.Include(x => x.ProductCategory).FirstOrDefault(p => p.ID == id);
    }

    public IEnumerable<Product> GetByCategory(int categoryId)
    {
        return _context.Products
            .Include(x => x.ProductCategory)
            .Where(x => x.ProductCategoryId == categoryId)
            .ToList();
    }

    public IEnumerable<Product> Search(string search)
    {
        return _context.Products
            .Include(x => x.ProductCategory)
            .Where(x =>
                x.ProductName.Contains(search) ||
                x.ProductType.Contains(search) ||
                x.ProductCategory.CategoryName.Contains(search))
            .ToList();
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