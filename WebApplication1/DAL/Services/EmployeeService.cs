using WebApplication1.Data;
using WebApplication1.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Services;

public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Employee> _table;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
            _table = _context.Set<Employee>();
        }

        public IQueryable<Employee> GetAll()
        {
            return _table.AsQueryable();
        }

        public Employee? GetById(int id)
        {
            return _table.FirstOrDefault(u => u.ID == id);
        }

        public void Add(Employee employee)
        {
            _table.Add(employee);
            _context.SaveChanges();
        }

        public void Update(Employee employee)
        {
            var user = _table.FirstOrDefault(u => u.ID == employee.ID);

            if (user != null)
            {
                user.FirstName = employee.FirstName;
                user.LastName = employee.LastName;
                user.DateHired = employee.DateHired;
                user.Position = employee.Position;

                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var user = _table.FirstOrDefault(u => u.ID == id);

            if (user != null)
            {
                _table.Remove(user);
                _context.SaveChanges();
            }
        }
    }