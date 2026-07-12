using DAL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace StoreFrontUI.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;

        public CartController(ICartService cartService, IOrderService orderService)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        private int GetCustomerId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            int customerId = GetCustomerId();

            _cartService.AddToCart(customerId, productId);

            return Json(new
            {
                success = true
            });
        }

        public IActionResult Index()
        {
            int customerId = GetCustomerId();

            var cartItems = _cartService.GetCartItems(customerId);

            return View(cartItems);
        }

        [HttpPost]
        public IActionResult IncreaseQuantity(int productId)
        {
            int customerId = GetCustomerId();

            _cartService.IncreaseQuantity(customerId, productId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DecreaseQuantity(int productId)
        {
            int customerId = GetCustomerId();

            _cartService.DecreaseQuantity(customerId, productId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            int customerId = GetCustomerId();

            _cartService.RemoveItem(customerId, productId);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetMiniCart()
        {
            int customerId = GetCustomerId();

            var items = _cartService.GetCartItems(customerId)
                .Select(x => new
                {
                    x.ProductID,
                    x.Product.ProductName,
                    x.Product.ImagePath,
                    x.Product.Price,
                    x.Quantity
                })
                .ToList();

            decimal total = items.Sum(x => x.Price * x.Quantity);

            return Json(new
            {
                items,
                total
            });
        }

        [HttpGet]
        public IActionResult GetCartCount()
        {
            int customerId = GetCustomerId();

            var count = _cartService.GetCartItems(customerId)
                .Sum(x => x.Quantity);

            return Json(count);
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            int customerId = GetCustomerId();

            int orderId = _orderService.Checkout(customerId);

            return RedirectToAction("Success", new { id = orderId });
        }

        public IActionResult Success(int id)
        {
            ViewBag.OrderId = id;

            return View();
        }
    }
}