using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
        
        public IActionResult GetData()
        {
            var cards = new List<CardModel>
            {
                new CardModel { Id = 1, Title = "Card 1", Text = "This is the text for Card 1.", Suffix = "Suffix 1" },
                new CardModel { Id = 2, Title = "Card 2", Text = "This is the text for Card 2.", Suffix = "Suffix 2" },
                new CardModel { Id = 3, Title = "Card 3", Text = "This is the text for Card 3.", Suffix = "Suffix 3" },
                new CardModel { Id = 4, Title = "Card 4", Text = "This is the text for Card 4.", Suffix = "Suffix 4" }
            };

            return Json(new
            {
                data = cards
            });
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
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
