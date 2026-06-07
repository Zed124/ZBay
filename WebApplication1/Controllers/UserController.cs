using DAL.Entities;
using DAL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetData([FromBody] GridTableModel model)
        {
            var query = _userService.GetAll();

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                query = query.Where(u =>
                    u.FirstName.Contains(model.Search) ||
                    u.LastName.Contains(model.Search) ||
                    u.Email.Contains(model.Search));
            }

            if (string.IsNullOrWhiteSpace(model.ColumnName) == false)
            {
                query = model.IsAsc
                    ? query.OrderBy(u => EF.Property<object>(u, model.ColumnName))
                    : query.OrderByDescending(u => EF.Property<object>(u, model.ColumnName));
            }
            else
            {
                query = query.OrderBy(u => u.ID);
            }

            int totalUsers = query.Count();

            var users = query
                .Skip((model.Page - 1) * model.PageSize)
                .Take(model.PageSize)
                .AsEnumerable()
                .Select(x => x.ToViewModel())
                .ToList();

            int totalPages = (int)Math.Ceiling(
                (double)totalUsers / model.PageSize);

            return Json(new
            {
                data = users,
                totalPages = totalPages
            });
        }

        [HttpPost]
        public IActionResult AddUser(UserViewModel model)
        {
            User entity = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                MobileNo = model.MobileNo,
                Age = model.Age,
                Gender = model.Gender
            };

            _userService.Add(entity);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }
            var user = _userService.GetById(id.Value);
            if (user == null)
            {
                return NotFound();
            }
            return View(user.ToViewModel());
        }

        [HttpPost]
        public IActionResult Edit(UserViewModel model)
        {
            var user = _userService.GetById(model.ID);
            if (user == null)
            {
                return NotFound();
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.MobileNo = model.MobileNo;
            user.Age = model.Age;
            user.Gender = model.Gender;

            _userService.Update(user);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue)
            {
                return BadRequest();
            }
            var user = _userService.GetAll().FirstOrDefault(u => u.ID == id);
            if (user == null)
            {
                return NotFound();
            }
            _userService.Delete(user);
            return RedirectToAction("Index");
        }
    }
}