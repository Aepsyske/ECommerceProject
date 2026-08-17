using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.LoginVM;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePL.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpGet]
        public ActionResult Login(string? returnUrl = null)
        {
            {
                if (User.Identity?.IsAuthenticated == true)
                    return RedirectToAction("Index", "Product");

                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var user = await _authenticationService.LoginAsync(model);
                if (user)
                {
                    // Redirect back to returnUrl (e.g., /Basket) if local, otherwise default to Products
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Product");
                }

                ModelState.AddModelError("", "Invalid Email Or Password");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed To Login : {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Product");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var success = await _authenticationService.RegisterAsync(model);
                if (success)
                {
                    return RedirectToAction("Index", "Product");
                }

                ModelState.AddModelError("", "Registration failed. Please try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Logout()
        {
            await _authenticationService.LogoutAsync();
            return RedirectToAction("Index", "Product");
        }
    }
}