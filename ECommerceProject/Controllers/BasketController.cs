using ECommerceBL.ViewModels.BasketVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ECommercePL.Controllers
{
    [Authorize(Roles = "Admin, Customer")]
    public class BasketController : Controller
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string basketId = GetOrCreateBasketId();
            var basket = await _basketService.GetBasketAsync(basketId);

            // If no basket exists in Redis yet, create an empty view model
            basket ??= new GetBasketViewModel { ID = basketId };

            return View(basket);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int ProductID)
        {
            var BasketID = GetOrCreateBasketId();
            if (!string.IsNullOrEmpty(BasketID))
            {
                var b = await _basketService.RemoveItemFromBasketAsync(BasketID, ProductID);
                TempData["SuccessMessage"] = "Product Deleted Successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearBasket()
        {
            // Retrieve the basket ID directly from cookie or claims
            string basketId = GetOrCreateBasketId();

            if (!string.IsNullOrEmpty(basketId))
            {
                await _basketService.ClearBasketAsync(basketId);
                TempData["SuccessMessage"] = "Basket cleared successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<ActionResult> AddToBasket(int ProductID)
        {
            string BasketID = GetOrCreateBasketId();
            bool success = await _basketService.AddItemToBasketAsync(BasketID, ProductID);
            if (!success)
            {
                TempData["ErrorMessage"] = "Could not add product to cart.";
                return RedirectToAction("Index", "Product");
            }

            TempData["SuccessMessage"] = "Product added to cart!";
            return RedirectToAction("Index", "Product");
        }
        private string GetOrCreateBasketId()
        {
            // Use logged-in User ID if authenticated, or a persistent Cookie for guest users
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            }

            var basketId = Request.Cookies["BasketId"];
            if (string.IsNullOrEmpty(basketId))
            {
                basketId = Guid.NewGuid().ToString();
                Response.Cookies.Append("BasketId", basketId, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    HttpOnly = true,
                    Secure = true
                });
            }

            return basketId;
        }
    }
}
