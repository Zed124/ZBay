using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Collections.Generic;
using WebApplication1.Classes;
using WebApplication1.Models;
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        
        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public IActionResult Register(UserModel model)
        {
            Globals.Users.Add(model);
            return RedirectToAction("LoginSuccess");
        }

        public IActionResult LoginSuccess()
        {
            return View();
        }

        public IActionResult Employees()
        {
            Employee emp1 = new Employee();
            Employee emp2 = new Employee();
            Employee emp3 = new Employee();
            Employee emp4 = new Employee();
            Employee emp5 = new Employee();

            emp1.Id = 1;
            emp1.Name = "John Doe";
            emp1.Age = 30;
            emp1.Join_Date = new DateTime(2020, 1, 1);

            emp2.Id = 2;
            emp2.Name = "Jane Smith";
            emp2.Age = 28;
            emp2.Join_Date = new DateTime(2021, 6, 15);

            emp3.Id = 3;
            emp3.Name = "Michael Brown";
            emp3.Age = 45;
            emp3.Join_Date = new DateTime(2015, 9, 30);

            emp4.Id = 4;
            emp4.Name = "Emily Johnson";
            emp4.Age = 34;
            emp4.Join_Date = new DateTime(2018, 3, 12);

            emp5.Id = 5;
            emp5.Name = "Carlos Martinez";
            emp5.Age = 26;
            emp5.Join_Date = new DateTime(2022, 11, 1);

            var employees = new List<Classes.Employee> { emp1, emp2, emp3, emp4, emp5 };

            return View(employees);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
