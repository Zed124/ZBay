using DAL.Entities;

namespace DAL.Services
{
    public interface IUserService
    {
        IQueryable<User> GetAll();
        User GetById(int id);
        void Add(User entity);
        void Update(User entity);
        void Delete(User entity);
    }
}