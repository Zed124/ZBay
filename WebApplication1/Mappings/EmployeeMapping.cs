using WebApplication1.DAL.Entities;
using WebApplication1.ViewModels;

namespace WebApplication1.Mappings
{
    public static class EmployeeMapping
    {
        public static EmployeeViewModel ToViewModel(this Employee employee)
        {
            return new EmployeeViewModel
            {
                ID = employee.ID,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateHired = employee.DateHired,
                Position = employee.Position
            };
        }
        public static Employee ToEntity(this EmployeeViewModel model)
        {
            return new Employee
            {
                ID = model.ID,
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateHired = model.DateHired,
                Position = model.Position
            };
        }
    }
}