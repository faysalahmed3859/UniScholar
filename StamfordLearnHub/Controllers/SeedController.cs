using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StamfordLearnHub.Models;

namespace StamfordLearnHub.Controllers
{
    public class SeedController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SeedController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> CreateTestUser()
        {
            string testEmail = "admin1@gmail.com";

            var user = await _userManager.FindByEmailAsync(testEmail);
            if (user == null)
            {
                var testUser = new ApplicationUser
                {
                    UserName = testEmail,
                    Email = testEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",     // <-- Add this!
                                            // Set any other required fields here
                };


                var result = await _userManager.CreateAsync(testUser, "Admin@12345");
                if (result.Succeeded)
                {
                    if (!await _roleManager.RoleExistsAsync("Admin"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    }
                    await _userManager.AddToRoleAsync(testUser, "Admin");
                }
            }

            return Content("Test user created (or already exists)");
        }
    }
}
