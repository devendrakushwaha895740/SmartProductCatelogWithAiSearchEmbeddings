using Microsoft.EntityFrameworkCore;
using SmartProductCatalog.Entities;

namespace SmartProductCatalog.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync())
        {
            return;
        }

        db.Products.AddRange(
            new Product { Name = "Trail Runner X", Description = "Cushioned trail shoes with reliable grip for long-distance running.", Category = "Shoes", Price = 129.99m },
            new Product { Name = "City Walker", Description = "Lightweight everyday walking shoes with breathable mesh and arch support.", Category = "Shoes", Price = 89.99m },
            new Product { Name = "Classic Oxford", Description = "Polished leather Oxford shoes for work and formal occasions.", Category = "Shoes", Price = 149.99m },
            new Product { Name = "Performance Tee", Description = "Moisture-wicking running shirt with a soft, quick-dry fabric.", Category = "Shirts", Price = 34.99m },
            new Product { Name = "Organic Cotton Shirt", Description = "Comfortable organic cotton casual shirt with a relaxed fit.", Category = "Shirts", Price = 42.50m },
            new Product { Name = "Merino Base Layer", Description = "Warm, odor-resistant merino wool shirt for outdoor activities.", Category = "Shirts", Price = 74.99m },
            new Product { Name = "QuietSound Headphones", Description = "Wireless over-ear headphones with active noise cancellation.", Category = "Headphones", Price = 199.99m },
            new Product { Name = "Studio Monitor Pro", Description = "Detailed wired headphones designed for music production and mixing.", Category = "Headphones", Price = 249.99m },
            new Product { Name = "Pocket Wireless Buds", Description = "Compact wireless earbuds with a charging case and clear calls.", Category = "Headphones", Price = 69.99m },
            new Product { Name = "Commuter Backpack", Description = "Water-resistant laptop backpack with organized work compartments.", Category = "Bags", Price = 79.99m },
            new Product { Name = "Canvas Weekender", Description = "Durable canvas travel bag with a roomy main compartment.", Category = "Bags", Price = 94.99m },
            new Product { Name = "Leather Messenger", Description = "Full-grain leather messenger bag with an adjustable shoulder strap.", Category = "Bags", Price = 179.99m },
            new Product { Name = "Insulated Travel Mug", Description = "Stainless steel mug that keeps coffee hot during a long commute.", Category = "Accessories", Price = 24.99m },
            new Product { Name = "Fitness Smartwatch", Description = "Fitness watch with heart-rate tracking, GPS, and sleep insights.", Category = "Accessories", Price = 159.99m },
            new Product { Name = "Polarized Sun Glasses", Description = "Lightweight polarized sunglasses with UV protection for bright days.", Category = "Accessories", Price = 54.99m });

        await db.SaveChangesAsync();
    }
}
