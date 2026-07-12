using DAL.Entities;
using DAL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services;

public class UserService : BaseService, IUserService
{
    private readonly DbSet<User> _table;

    public UserService(AppDbContext context) : base(context)
    {
        _table = _context.Set<User>();
    }

    public IQueryable<User> GetAll()
    {
        return _table;
    }

    public User GetById(int? id)
    {
        return _table.Include(u => u.Roles).ThenInclude(r => r.Sidebars).FirstOrDefault(u => u.ID == id);
    }

    public void Add(User entity)
    {
        _table.Add(entity);
        _context.SaveChanges();
    }

    public void Update(User entity)
    {
        _context.SaveChanges();
    }

    public void Delete(User entity)
    {
        _table.Remove(entity);
        _context.SaveChanges();
    }
}