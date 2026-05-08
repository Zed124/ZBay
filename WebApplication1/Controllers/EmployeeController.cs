using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL.Entities;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            var models = _employeeService.GetAll();
            return View(models);
        }

        public IActionResult Edit(int id)
        {
            var model = _employeeService.GetById(id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Employee model)
        {
            _employeeService.Update(model);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _employeeService.Delete(id);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee newEmployee)
        {
            _employeeService.Add(newEmployee);

            return RedirectToAction("Index");
        }
    }
}