using InventoryApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InventoryApi.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher<AppUser> passwordHasher)
    {
        if (!await context.Users.AnyAsync())
        {
            var admin = new AppUser
            {
                Username = "admin",
                Role = "Admin",
                CreatedAtUtc = DateTime.UtcNow
            };
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

            var staff = new AppUser
            {
                Username = "staff",
                Role = "Staff",
                CreatedAtUtc = DateTime.UtcNow
            };
            staff.PasswordHash = passwordHasher.HashPassword(staff, "Staff@123");

            // ห้ามกำหนด Id เอง เพื่อให้ PostgreSQL Identity sequence รันเลขอัตโนมัติ
            context.Users.AddRange(admin, staff);
            await context.SaveChangesAsync();
        }

        var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "admin");

        if (!await context.Products.AnyAsync())
        {
            context.Products.AddRange(
                new Product
                {
                    Name = "Mechanical Keyboard",
                    Price = 2500m,
                    Stock = 10,
                    CreatedByUserId = adminUser?.Id
                },
                new Product
                {
                    Name = "Wireless Mouse",
                    Price = 1200m,
                    Stock = 25,
                    CreatedByUserId = adminUser?.Id
                }
            );

            await context.SaveChangesAsync();
            return;
        }

        // Backfill: กรณีทำ Migration รอบแรกไว้ก่อนแล้วค่อยเพิ่ม CreatedByUserId ใน Migration รอบที่ 2
        if (adminUser is not null)
        {
            var orphanProducts = await context.Products
                .Where(p => p.CreatedByUserId == null)
                .ToListAsync();

            if (orphanProducts.Count > 0)
            {
                foreach (var item in orphanProducts)
                {
                    item.CreatedByUserId = adminUser.Id;
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
