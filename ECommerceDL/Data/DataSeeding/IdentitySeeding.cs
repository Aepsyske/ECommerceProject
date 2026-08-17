using ECommerceDL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerceDL.Data.DataSeeding
{
    public static class IdentitySeeding
    {
        public static async Task<bool> SeedData(RoleManager<IdentityRole> roleManager, UserManager<UserApplication> userManager)
        {
            try
            {
                var roles = new List<string> { "Admin", "Customer", "Banned" };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                if (!await userManager.Users.AnyAsync())
                {
                    var user1 = new UserApplication()
                    {
                        DisplayName = "Abdelaziz Tantawy",
                        UserName = "AbdelazizTantawy",
                        Email = "Abdelaziztantawy1@gmail.com",
                        PhoneNumber = "0123123142",
                        EmailConfirmed = true
                    };

                    var user2 = new UserApplication()
                    {
                        DisplayName = "Customer Test",
                        UserName = "CustomerTest",
                        Email = "Customer@gmail.com",
                        PhoneNumber = "01198765432",
                        EmailConfirmed = true
                    };

                    var user3 = new UserApplication()
                    {
                        DisplayName = "Banned",
                        UserName = "Banned",
                        Email = "Banned@gmail.com",
                        PhoneNumber = "01197114512",
                        EmailConfirmed = true
                    };

                    const string defaultPassword = "Pass@123";

                    var result1 = await userManager.CreateAsync(user1, defaultPassword);
                    if (result1.Succeeded) await userManager.AddToRoleAsync(user1, "Admin");

                    var result2 = await userManager.CreateAsync(user2, defaultPassword);
                    if (result2.Succeeded) await userManager.AddToRoleAsync(user2, "Customer");

                    var result3 = await userManager.CreateAsync(user3, defaultPassword);
                    if (result3.Succeeded) await userManager.AddToRoleAsync(user3, "Banned");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed: {ex.Message}");
                return false;
            }
        }
    }
}