using Products.Domain.Entities;
using Products.Infrastructure.Auth;

namespace Products.Infrastructure.Persistence;

public static class DbSeeder
{
    public static void Seed(ProductsDbContext db, DemoAuthOptions demoAuth)
    {
        SeedAdmin(db, demoAuth);

        if (db.Products.Any())
        {
            return;
        }

        db.Products.AddRange(
            Product.Create("Classic Tee", "Red", 19.99m, "Cotton crew neck"),
            Product.Create("Running Shorts", "Blue", 29.50m, "Lightweight training shorts"),
            Product.Create("Wool Beanie", "Red", 14.00m, null),
            Product.Create("Canvas Tote", "Green", 12.75m, "Everyday carry bag"),
            Product.Create("Linen Shirt", "White", 45.00m, "Relaxed fit"),
            Product.Create("Denim Jacket", "Blue", 68.00m, "Washed finish"),
            Product.Create("Leather Belt", "Black", 22.50m, null));

        db.SaveChanges();
    }

    private static void SeedAdmin(ProductsDbContext db, DemoAuthOptions demoAuth)
    {
        if (db.Users.Any()
            || string.IsNullOrWhiteSpace(demoAuth.Username)
            || string.IsNullOrWhiteSpace(demoAuth.PasswordHash))
        {
            return;
        }

        db.Users.Add(User.Create(demoAuth.Username, demoAuth.PasswordHash));
        db.SaveChanges();
    }
}
