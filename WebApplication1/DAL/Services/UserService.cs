using Microsoft.EntityFrameworkCore;
using WebApplication1.DAL.Entities;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly DbSet<User> _table;

        public UserService(AppDbContext context)
        {
            _context = context;
            _table = _context.Set<User>();
        }

        public IQueryable<User> GetAll()
        {
            return _table;
        }

        public User? GetById(int id)
        {
            return _table.FirstOrDefault(u => u.ID == id);
        }

        public void Add(User model)
        {
            var entity = new User();

            entity.FirstName = model.FirstName;
            entity.LastName = model.LastName;
            entity.Email = model.Email;
            entity.MobileNo = model.MobileNo;
            entity.Age = model.Age;
            entity.Gender = model.Gender;

            _table.Add(entity);
            _context.SaveChanges();
        }

        public void Update(User model)
        {
            var user = _table.FirstOrDefault(u => u.ID == model.ID);

            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.MobileNo = model.MobileNo;
                user.Age = model.Age;
                user.Gender = model.Gender;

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
}