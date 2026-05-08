using WebApplication1.DAL.Entities;
using WebApplication1.Models;

namespace WebApplication1.Services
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