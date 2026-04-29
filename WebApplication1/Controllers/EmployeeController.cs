using Microsoft.AspNetCore.Mvc;
using WebApplication1.Classes;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private List<EmployeeModel> DataList = Globals.Employees; 
        public IActionResult Employees()
        {
            var models = DataList;
            return View(models);
        }

        public IActionResult Edit(int id)
        {
            var model = DataList.FirstOrDefault(u => u.ID == id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(EmployeeModel model)
        {
            var user = DataList.FirstOrDefault(u => u.ID == model.ID);
            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.DateHired = model.DateHired;
                user.Position = model.Position;
            }
            return RedirectToAction("Employees");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = DataList.FirstOrDefault(u => u.ID == id);
            if (user != null)
            {
                DataList.Remove(user);
            }
            return RedirectToAction("Employees");
        }

        [HttpPost]
        public IActionResult AddEmployee(EmployeeModel newEmployee)
        {
            if (newEmployee != null)
            {
                // Generate next ID manually (since you're not using auto increment)
                int nextId = Globals.Employees.Any() ? Globals.Employees.Max(u => u.ID) + 1 : 1;

                newEmployee.ID = nextId;

                Globals.Employees.Add(newEmployee);
            }

            return RedirectToAction("Employees");
        }
    }
}
