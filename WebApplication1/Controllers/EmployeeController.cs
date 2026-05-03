using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DAL.Entities;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Employees()
        {
            var models = _context.Employees.ToList();
            return View(models);
        }

        public IActionResult Edit(int id)
        {
            var model = _context.Employees.FirstOrDefault(u => u.ID == id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Employee model)
        {
            var user = _context.Employees.FirstOrDefault(u => u.ID == model.ID);

            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.DateHired = model.DateHired;
                user.Position = model.Position;

                _context.SaveChanges();
            }

            return RedirectToAction("Employees");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _context.Employees.FirstOrDefault(u => u.ID == id);

            if (user != null)
            {
                _context.Employees.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction("Employees");
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee newEmployee)
        {
            if (newEmployee != null)
            {
                _context.Employees.Add(newEmployee);
                _context.SaveChanges();
            }

            return RedirectToAction("Employees");
        }
    }
}