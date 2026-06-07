using DAL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using DAL.Entities;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetData([FromBody] GridTableModel model)
        {
            var query = _employeeService.GetAll();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                query = query.Where(e =>
                    e.FirstName.Contains(model.Search) ||
                    e.LastName.Contains(model.Search) ||
                    e.Position.Contains(model.Search));
            }

            if (!string.IsNullOrWhiteSpace(model.ColumnName))
            {
                query = model.IsAsc
                    ? query.OrderBy(e => EF.Property<object>(e, model.ColumnName))
                    : query.OrderByDescending(e => EF.Property<object>(e, model.ColumnName));
            }
            else
            {
                query = query.OrderBy(e => e.ID);
            }

            int totalEmployees = query.Count();

            List<EmployeeViewModel> models = query
                .Skip((model.Page - 1) * model.PageSize)
                .Take(model.PageSize)
                .AsEnumerable()
                .Select(x => x.ToModel())
                .ToList();

            int totalPages = (int)Math.Ceiling(
                (double)totalEmployees / model.PageSize);

            return Json(new
            {
                data = models,
                totalPages = totalPages
            });
        }

        [HttpPost]
        public IActionResult AddEmployee(EmployeeViewModel model)
        {
            Employee employee = new Employee
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateHired = model.DateHired,
                Position = model.Position
            };

            _employeeService.Add(employee);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }
            var employee = _employeeService.GetById(id.Value);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee.ToModel());
        }

        [HttpPost]
        public IActionResult Edit(EmployeeViewModel model)
        {
            var employee = _employeeService.GetById(model.ID);

            if (employee == null)
            {
                return NotFound();
            }

            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.DateHired = model.DateHired;
            employee.Position = model.Position;

            _employeeService.Update(employee);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }
            var employee = _employeeService.GetById(id.Value);
            if (employee == null)
            {
                return NotFound();
            }
            _employeeService.Delete(employee);
            return RedirectToAction("Index");
        }
    }
}