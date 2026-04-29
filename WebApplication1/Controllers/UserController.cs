using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private List<UserModel> DataList = Globals.Users;

        public IActionResult Users()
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
        public IActionResult Edit(UserModel model)
        {
            var user = DataList.FirstOrDefault(u => u.ID == model.ID);
            if (user != null)
            {
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.MobileNo = model.MobileNo;
                user.Age = model.Age;
                user.Gender = model.Gender;
            }
            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = DataList.FirstOrDefault(u => u.ID == id);
            if (user != null)
            {
                DataList.Remove(user);
            }
            return RedirectToAction("Users");
        }

        [HttpPost]
        public IActionResult AddUser(UserModel newUser)
        {
            if (newUser != null)
            {
                // Generate next ID manually (since you're not using auto increment)
                int nextId = Globals.Users.Any() ? Globals.Users.Max(u => u.ID) + 1 : 1;

                newUser.ID = nextId;

                Globals.Users.Add(newUser);
            }

            return RedirectToAction("Users");
        }
    }
}
