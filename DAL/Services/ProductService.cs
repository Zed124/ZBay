using DAL;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly DbSet<Product> _table;

    public ProductService(AppDbContext context)
    {
        _context = context;
        _table = _context.Set<Product>();
    }
    public IQueryable<Product> GetAll()
    {
        return _table
            .Include(p => p.ProductCategory);
    }
    public Product GetById(int id)
    {
        return _table.FirstOrDefault(p => p.ID == id);
    }

    public void Add(Product product)
    {
        _table.Add(product);
        _context.SaveChanges();
    }

    public void Update(Product product)
    {
        _context.SaveChanges();
    }

    public void Delete(Product product)
    {
        _table.Remove(product);
        _context.SaveChanges();
    }
}