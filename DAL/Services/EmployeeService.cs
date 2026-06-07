using Microsoft.EntityFrameworkCore;
using DAL;
using DAL.Services;
using DAL.Entities;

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
            return _table;
        }

        public Employee GetById(int id)
        {
            return _table.FirstOrDefault(u => u.ID == id);
        }

        public void Add(Employee employee)
        {
            _table.Add(employee);
            _context.SaveChanges();
        }

        public void Update(Employee model)
        {
            var user = _table.FirstOrDefault(u => u.ID == model.ID);

            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.DateHired = model.DateHired;
                user.Position = model.Position;

                _context.SaveChanges();
            }
        }

        public void Delete(Employee entity)
        {
                _table.Remove(entity);
                _context.SaveChanges();
        }
    }