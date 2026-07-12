using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace StoreFrontUI.Controllers
{
    public class BaseController : Controller
    {
        protected int GetCustomerId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}