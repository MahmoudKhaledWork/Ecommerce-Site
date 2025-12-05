using Ecommerce.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.DAL.Context
{
    public class EcommerceContextSeed
    {
        public static async Task SeedUserAsync(IServiceProvider service)
        {
            var roleManager = service.GetRequiredService<RoleManager<AppRole>>();
            var userManager = service.GetRequiredService<UserManager<AppUser>>();

            // Use curly braces {} for array initialization
            string[] roles = new[] { "Admin", "Leader", "CoLeader", "Uploader", "Customer" };

            // Create roles if they don't exist
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new AppRole { Name = role });
                }
            }

            // Helper function to create users
            async Task CreateUserAsync(string email, string username, string fullName, string role)
            {
                if (await userManager.FindByEmailAsync(email) == null)
                {
                    var user = new AppUser
                    {
                        UserName = username,
                        FullName = fullName,
                        Email = email,
                        EmailConfirmed = true,
                        PhoneNumber = "123456789"
                    };
                    await userManager.CreateAsync(user, "Pa$$w0rd");
                    await userManager.AddToRoleAsync(user, role);
                }
            }

            // Seed users
            await CreateUserAsync("Admin@site.com", "Admin", "Administrator", "Admin");
            await CreateUserAsync("Leader@site.com", "Leader", "Leader", "Leader");
            await CreateUserAsync("CoLeader@site.com", "CoLeader", "CoLeader", "CoLeader");
            await CreateUserAsync("Uploader@site.com", "Uploader", "Uploader", "Uploader");
            await CreateUserAsync("Customer@site.com", "Customer", "Customer", "Customer");
        }
        public static async Task SeedCategoryAsync(EcommerceDbContext _context)
        {
            if (!_context.Categories.Any())
            {
                var Categories = new List<Category>()
                {
                     new Category {  Name = "MensWear" },
                     new Category {  Name = "WomensWear" },
                     new Category {  Name = "Shoes" },
                };
                await _context.Categories.AddRangeAsync(Categories);
                await _context.SaveChangesAsync();
            }

        }
        public static async Task SeedApprovalStatusAsync(EcommerceDbContext _context)
        {
            if (!_context.ApprovalStatuses.Any())
            {
                var statuses = new List<ApprovalStatus>
                {
                    new ApprovalStatus { Name = "Pending" },
                    new ApprovalStatus { Name = "Approved" },
                    new ApprovalStatus { Name = "Rejected" }
                };

                await _context.ApprovalStatuses.AddRangeAsync(statuses);
                await _context.SaveChangesAsync();
            }
        }

    }
}
