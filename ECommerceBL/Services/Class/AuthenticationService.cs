using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.LoginVM;
using ECommerceDL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Class
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<UserApplication> _userManager;
        private readonly SignInManager<UserApplication> _signInManager;

        public AuthenticationService(UserManager<UserApplication> userManager, SignInManager<UserApplication> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<bool> LoginAsync(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null) return false;

            if (await _userManager.IsInRoleAsync(user, "Banned"))
            {
                throw new Exception("Your account has been banned.");
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists is not null) throw new Exception($"User With Email '{model.Email}' Already Exists!");

            var user = new UserApplication()
            {
                DisplayName = $"{model.FirstName} {model.LastName}",
                Email = model.Email,
                UserName = $"{model.FirstName}{model.LastName}"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Registration Failed: {errors}");
            }

            await _userManager.AddToRoleAsync(user, "Customer");
            await _signInManager.SignInAsync(user, isPersistent: true);

            return true;
        }
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
