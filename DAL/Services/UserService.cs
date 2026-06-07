using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services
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

        public User GetById(int id)
        {
            return _table.FirstOrDefault(u => u.ID == id);
        }

        public void Add(User entity)
        {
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

        public void Delete(User entity)
        {
            _table.Remove(entity);
            _context.SaveChanges();
        }
    }
}