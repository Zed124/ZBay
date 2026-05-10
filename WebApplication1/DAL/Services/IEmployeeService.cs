using WebApplication1.DAL.Entities;

namespace WebApplication1.Services
{
    public interface IEmployeeService
    {
        IQueryable<Employee> GetAll();

        Employee? GetById(int id);

        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);
    }
}