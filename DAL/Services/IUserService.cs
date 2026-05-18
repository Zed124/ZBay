using DAL.Entities;

namespace DAL.Services
{
    public interface IUserService
    {
        IQueryable<User> GetAll();

        User? GetById(int id);

        void Add(User model);

        void Update(User model);

        void Delete(int id);
    }
}