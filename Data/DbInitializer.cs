using EcommerceRazor.Models;

namespace EcommerceRazor.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Products.Any()) return; // sudah ada data

        context.Products.AddRange(
            new Product { Name = "Kopi Hitam", Description = "Kopi robusta asli", Price = 25000, ImageUrl = "/images/kopi.jpg" },
            new Product { Name = "Teh Hijau", Description = "Teh hijau organik", Price = 20000, ImageUrl = "/images/teh.jpg" },
            new Product { Name = "Gula Aren", Description = "Gula aren asli", Price = 15000, ImageUrl = "/images/gula.jpg" }
        );

        context.SaveChanges();
    }
}
