using Microsoft.EntityFrameworkCore;
using DAL;
using DAL.Entities;
using DAL.Services.Interfaces;

namespace DAL.Services;

public class EmployeeService : BaseService, IEmployeeService
{
    private readonly DbSet<Employee> _table;

    public EmployeeService(AppDbContext context) : base(context)
    {
        _table = _context.Set<Employee>();
    }

    public IQueryable<Employee> GetAll()
    {
        return _table;
    }

    public Employee GetById(int? id)
    {
        return _table.FirstOrDefault(u => u.ID == id);
    }

    public void Add(Employee entity)
    {
        _table.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Employee entity)
    {
        _context.SaveChanges();
    }

    public void Delete(Employee entity)
    {
        _table.Remove(entity);
        _context.SaveChanges();
    }
}