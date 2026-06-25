using ECommerce.Infrustructure.Persistance.Data;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrustructure.Persistance.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            ECommerceDbContext _db,
            UserManager<ApplicationUser> _userManager,
            RoleManager<IdentityRole> _roleManager)
        {
            await _db.Database.MigrateAsync();

            await SeedRoles(_roleManager);

            await SeedAdmin(_userManager);

            await SeedCategories(_db);

            await SeedProducts(_db);
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "User" };

            foreach(var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
        private static async Task SeedAdmin(UserManager<ApplicationUser> userManager)
        {
            var email = "admin@admin.com";

            var admin = await userManager.FindByEmailAsync(email);

            if (admin != null)
                return;

            var user = new ApplicationUser
            {
                FirstName = "System",
                LastName = "Admin",
                UserName = "admin",
                Email = email
            };

            await userManager.CreateAsync(user, "Admin123!");

            await userManager.AddToRoleAsync(user, "Admin");
        }

        private static async Task SeedCategories(ECommerceDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return;

            var categories = new List<Category>
            {
                new Category { Name = "Electronics" },
                new Category { Name = "Clothing" },
                new Category { Name = "Books" },
                new Category { Name = "Sports" }
            };

            await context.Categories.AddRangeAsync(categories);

            await context.SaveChangesAsync();
        }

        private static async Task SeedProducts(ECommerceDbContext context)
        {
            if (await context.Products.AnyAsync())
                return;

            var electronics = await context.Categories
                .FirstAsync(c => c.Name == "Electronics");

            var clothing = await context.Categories
                .FirstAsync(c => c.Name == "Clothing");

            var products = new List<Product>
            {
                new Product
                {
                    Name = "Laptop",
                    Price = 1500,
                    QuantityInStock = 10,
                    CategoryId = electronics.Id
                },

                new Product
                {
                    Name = "Smartphone",
                    Price = 900,
                    QuantityInStock = 20,
                    CategoryId = electronics.Id
                },

                new Product
                {
                    Name = "Headphones",
                    Price = 200,
                    QuantityInStock = 30,
                    CategoryId = electronics.Id
                },

                new Product
                {
                    Name = "T-Shirt",
                    Price = 40,
                    QuantityInStock = 50,
                    CategoryId = clothing.Id
                },

                new Product
                {
                    Name = "Jacket",
                    Price = 120,
                    QuantityInStock = 25,
                    CategoryId = clothing.Id
                }
            };

            await context.Products.AddRangeAsync(products);

            await context.SaveChangesAsync();
        }
    }
}

