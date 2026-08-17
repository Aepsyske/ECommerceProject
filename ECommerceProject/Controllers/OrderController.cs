using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.OrderVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommercePL.Controllers
{
    [Authorize(Roles = "Admin, Customer")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 1. GET: /Order (Order History List)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        // 2. GET: /Order/Details/{id} (Single Order Details)
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            if (id == Guid.Empty) return BadRequest();

            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            return View(order);
        }

        // 3. GET: /Order/Checkout (Form Display)
        [HttpGet]
        public IActionResult Checkout()
        {
            return View(new AddOrderViewModel());
        }

        // 4. POST: /Order/Checkout (Submit Order)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(AddOrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string basketId = GetOrCreateBasketId();

            try
            {
                var order = await _orderService.AddOrderAsync(basketId, model);

                if (order == null)
                {
                    TempData["ErrorMessage"] = "Could not place order. Your shopping cart might be empty.";
                    return RedirectToAction("Index", "Basket");
                }

                TempData["SuccessMessage"] = "Order placed successfully!";
                return RedirectToAction(nameof(Success));
            }
            catch (Exception ex)
            {
                //ModelState.AddModelError(string.Empty, ex.Message);
                //return View(model);
                var innerException = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                ModelState.AddModelError(string.Empty, innerException);
                return View(model);
            }
        }

        // 5. GET: /Order/Success (Confirmation Page)
        [HttpGet]
        public IActionResult Success(string orderNumber)
        {
            if (string.IsNullOrEmpty(orderNumber))
            {
                return RedirectToAction("Index", "Order");
            }

            ViewBag.OrderNumber = orderNumber;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] // Uncomment when Identity Roles are enabled
        public async Task<IActionResult> Confirm(Guid id)
        {
            var result = await _orderService.ConfirmOrderAsync(id);

            if (result)
                TempData["SuccessMessage"] = "Order confirmed successfully!";
            else
                TempData["ErrorMessage"] = "Failed to confirm order or order was already cancelled.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] // Uncomment when Identity Roles are enabled
        public async Task<IActionResult> Cancel(Guid id)
        {
            var result = await _orderService.CancelOrderAsync(id);

            if (result)
                TempData["SuccessMessage"] = "Order cancelled successfully!";
            else
                TempData["ErrorMessage"] = "Failed to cancel order.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Deliver(Guid ID)
        {
            var result = await _orderService.DelieverOrderAsync(ID);

            if (result) TempData["SuccessMessage"] = "Order Delivered Successfully!";
            else TempData["ErrorMessage"] = "Failed To Deliver Order";

            return RedirectToAction(nameof(Index));
        }
        #region Helper Methods

        private string GetOrCreateBasketId()
        {
            // 1. Try to get logged-in User ID
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId)) return userId;
            }

            // 2. Fallback to guest cookie
            var basketId = Request.Cookies["BasketId"];
            if (string.IsNullOrEmpty(basketId))
            {
                basketId = Guid.NewGuid().ToString();
                Response.Cookies.Append("BasketId", basketId, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = true,
                    Secure = true,
                    IsEssential = true
                });
            }

            return basketId;
        }

        #endregion
    }
}