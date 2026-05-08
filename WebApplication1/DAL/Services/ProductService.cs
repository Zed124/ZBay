using Microsoft.EntityFrameworkCore;
using WebApplication1.DAL.Entities;
using WebApplication1.Data;
using WebApplication1.Models;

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
        return _table;
    }

    public Product GetById(int id)
    {
        return _table.FirstOrDefault(p => p.ID == id);
    }

    public bool Add(Product product)
    {
        _table.Add(product);
        int result =_context.SaveChanges();
        return result > 0 ? true : false;
    }

    public bool Update(Product product)
    {
        _table.Update(product);
        _context.SaveChanges();

        int result = _context.SaveChanges();
        return result > 0 ? true : false;
    }

    public bool Delete(int id)
    {
        var product = _table.FirstOrDefault(p => p.ID == id);
        if (product != null)
        {
            _table.Remove(product);
            int result = _context.SaveChanges();
            return result > 0 ? true : false;
        }
        return false;
    }
}