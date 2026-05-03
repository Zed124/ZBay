using Microsoft.AspNetCore.Mvc;
using WebApplication1.DAL.Entities;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Users()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult Edit(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.ID == id);
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User model)
        {
            var user = _context.Users.FirstOrDefault(u => u.ID == model.ID);

            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.MobileNo = model.MobileNo;
                user.Age = model.Age;
                user.Gender = model.Gender;

                _context.SaveChanges();
            }

            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.ID == id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction("Users");
        }

        [HttpPost]
        public IActionResult AddUser(User newUser)
        {
            if (newUser != null)
            {
                _context.Users.Add(newUser);
                _context.SaveChanges();
            }

            return RedirectToAction("Users");
        }
    }
}
