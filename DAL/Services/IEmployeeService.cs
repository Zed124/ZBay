using DAL.Entities;

namespace DAL.Services
{
    public interface IEmployeeService
    {
        IQueryable<Employee> GetAll();
        Employee GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(Employee employee);
    }
}