using InventoryManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();
        await SeedAsync(context);
    }

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync() ||
            await context.Brands.AnyAsync() ||
            await context.Suppliers.AnyAsync() ||
            await context.Products.AnyAsync())
        {
            return;
        }

        // 6 Categories: first 5 referenced by products, 6th left unreferenced
        var categories = new List<Category>
        {
            new() { Name = "Electronics", Description = "Computers, monitors, and electronic accessories" },
            new() { Name = "Peripherals", Description = "Keyboards, mice, and input devices" },
            new() { Name = "Networking", Description = "Routers, switches, and cables" },
            new() { Name = "Storage", Description = "External drives, SSDs, and flash media" },
            new() { Name = "Audio", Description = "Headsets, microphones, and speakers" },
            new() { Name = "Office Furniture", Description = "Desks, chairs, and ergonomic stands" }
        };

        // 6 Brands: first 5 referenced by products, 6th left unreferenced
        var brands = new List<Brand>
        {
            new() { Name = "Logitech", Description = "Computer peripherals and accessories" },
            new() { Name = "Dell", Description = "Enterprise computing and displays" },
            new() { Name = "TP-Link", Description = "Networking hardware and routers" },
            new() { Name = "Samsung", Description = "Memory, storage, and displays" },
            new() { Name = "Sony", Description = "Audio and consumer electronics" },
            new() { Name = "ApexGear", Description = "Reserve brand with no active products" }
        };

        // 6 Suppliers: first 5 referenced by products, 6th left unreferenced
        var suppliers = new List<Supplier>
        {
            new() { Name = "TechSource Distribution", Email = "orders@techsource.example.com", Phone = "555-0101" },
            new() { Name = "Global Hardware Supply", Email = "sales@globalhardware.example.com", Phone = "555-0102" },
            new() { Name = "NetLink Wholesale", Email = "support@netlink.example.com", Phone = "555-0103" },
            new() { Name = "Prime Components Ltd", Email = "billing@primecomponents.example.com", Phone = "555-0104" },
            new() { Name = "Metro Office Tech", Email = "contact@metroofficetech.example.com", Phone = "555-0105" },
            new() { Name = "Reserve Supply Co", Email = "info@reservesupply.example.com", Phone = "555-0106" }
        };

        context.Categories.AddRange(categories);
        context.Brands.AddRange(brands);
        context.Suppliers.AddRange(suppliers);
        await context.SaveChangesAsync();

        // 12 Products: includes 0 stock, low stock (1-5), and healthy stock (6+)
        // Uses only categories[0..4], brands[0..4], and suppliers[0..4]
        var products = new List<Product>
        {
            new()
            {
                Name = "Dell 27-inch QHD Monitor",
                SKU = "MON-DEL-2701",
                Price = 329.99m,
                StockQuantity = 0, // Out of stock
                CategoryId = categories[0].Id,
                BrandId = brands[1].Id,
                SupplierId = suppliers[0].Id
            },
            new()
            {
                Name = "Logitech MX Master 3S Mouse",
                SKU = "PER-LOG-3001",
                Price = 99.99m,
                StockQuantity = 2, // Low stock
                CategoryId = categories[1].Id,
                BrandId = brands[0].Id,
                SupplierId = suppliers[1].Id
            },
            new()
            {
                Name = "TP-Link AX3000 Wi-Fi 6 Router",
                SKU = "NET-TPL-6001",
                Price = 119.50m,
                StockQuantity = 4, // Low stock
                CategoryId = categories[2].Id,
                BrandId = brands[2].Id,
                SupplierId = suppliers[2].Id
            },
            new()
            {
                Name = "Samsung 1TB Portable SSD",
                SKU = "STR-SAM-1000",
                Price = 109.99m,
                StockQuantity = 5, // Low stock
                CategoryId = categories[3].Id,
                BrandId = brands[3].Id,
                SupplierId = suppliers[3].Id
            },
            new()
            {
                Name = "Sony WH-1000XM5 Headphones",
                SKU = "AUD-SON-5001",
                Price = 349.00m,
                StockQuantity = 12,
                CategoryId = categories[4].Id,
                BrandId = brands[4].Id,
                SupplierId = suppliers[4].Id
            },
            new()
            {
                Name = "Dell USB-C Docking Station",
                SKU = "ELC-DEL-4100",
                Price = 189.00m,
                StockQuantity = 8,
                CategoryId = categories[0].Id,
                BrandId = brands[1].Id,
                SupplierId = suppliers[0].Id
            },
            new()
            {
                Name = "Logitech K380 Wireless Keyboard",
                SKU = "PER-LOG-3800",
                Price = 39.99m,
                StockQuantity = 25,
                CategoryId = categories[1].Id,
                BrandId = brands[0].Id,
                SupplierId = suppliers[1].Id
            },
            new()
            {
                Name = "TP-Link 8-Port Gigabit Switch",
                SKU = "NET-TPL-1080",
                Price = 29.99m,
                StockQuantity = 18,
                CategoryId = categories[2].Id,
                BrandId = brands[2].Id,
                SupplierId = suppliers[2].Id
            },
            new()
            {
                Name = "Samsung 990 PRO 2TB NVMe SSD",
                SKU = "STR-SAM-2000",
                Price = 179.99m,
                StockQuantity = 10,
                CategoryId = categories[3].Id,
                BrandId = brands[3].Id,
                SupplierId = suppliers[3].Id
            },
            new()
            {
                Name = "Sony Studio Monitor Speakers",
                SKU = "AUD-SON-2200",
                Price = 249.50m,
                StockQuantity = 7,
                CategoryId = categories[4].Id,
                BrandId = brands[4].Id,
                SupplierId = suppliers[4].Id
            },
            new()
            {
                Name = "Logitech C920 HD Pro Webcam",
                SKU = "PER-LOG-9200",
                Price = 69.99m,
                StockQuantity = 15,
                CategoryId = categories[1].Id,
                BrandId = brands[0].Id,
                SupplierId = suppliers[0].Id
            },
            new()
            {
                Name = "Samsung 32-inch 4K Smart Monitor",
                SKU = "ELC-SAM-3200",
                Price = 399.99m,
                StockQuantity = 9,
                CategoryId = categories[0].Id,
                BrandId = brands[3].Id,
                SupplierId = suppliers[1].Id
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}
