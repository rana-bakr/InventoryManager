using InventoryManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var categories = new[]
        {
            new Category { Name = "Electronics", Description = "Electronic devices and accessories" },
            new Category { Name = "Computers", Description = "Computers and laptops" },
            new Category { Name = "Office", Description = "Office supplies" },
            new Category { Name = "Furniture", Description = "Home and office furniture" },
            new Category { Name = "Accessories", Description = "Device accessories" },
            new Category { Name = "Networking", Description = "Networking equipment" },
            new Category { Name = "Unassigned Demo", Description = "Intentionally has no products" }
        };
        var brands = new[]
        {
            new Brand { Name = "Dell", Description = "Computer technology" },
            new Brand { Name = "HP", Description = "Computers and printers" },
            new Brand { Name = "Lenovo", Description = "Computers and devices" },
            new Brand { Name = "Logitech", Description = "Computer accessories" },
            new Brand { Name = "Samsung", Description = "Electronics" },
            new Brand { Name = "TP-Link", Description = "Networking" },
            new Brand { Name = "Unused Brand", Description = "Intentionally has no products" }
        };
        var suppliers = new[]
        {
            new Supplier { Name = "Cairo Tech Supply", Email = "sales@cairotech.example", Phone = "01000000001" },
            new Supplier { Name = "Delta Distribution", Email = "info@delta.example", Phone = "01000000002" },
            new Supplier { Name = "Nile Wholesale", Email = "orders@nile.example", Phone = "01000000003" },
            new Supplier { Name = "Smart Office", Email = "hello@smartoffice.example", Phone = "01000000004" },
            new Supplier { Name = "Digital Source", Email = "contact@digitalsource.example", Phone = "01000000005" },
            new Supplier { Name = "Alex Supplies", Email = "team@alexsupplies.example", Phone = "01000000006" },
            new Supplier { Name = "Unused Supplier", Email = "unused@supplier.example" }
        };

        db.AddRange(categories);
        db.AddRange(brands);
        db.AddRange(suppliers);
        await db.SaveChangesAsync();

        var products = new[]
        {
            new Product { Name="Dell Latitude 5440", SKU="DEL-LAT-001", Price=42000, StockQuantity=0, CategoryId=categories[1].Id, BrandId=brands[0].Id, SupplierId=suppliers[0].Id },
            new Product { Name="HP ProBook 450", SKU="HP-PRO-002", Price=36500, StockQuantity=3, CategoryId=categories[1].Id, BrandId=brands[1].Id, SupplierId=suppliers[1].Id },
            new Product { Name="Lenovo ThinkPad E14", SKU="LEN-THK-003", Price=39000, StockQuantity=5, CategoryId=categories[1].Id, BrandId=brands[2].Id, SupplierId=suppliers[2].Id },
            new Product { Name="Logitech Mouse M185", SKU="LOG-MOU-004", Price=650, StockQuantity=25, CategoryId=categories[4].Id, BrandId=brands[3].Id, SupplierId=suppliers[3].Id },
            new Product { Name="Samsung SSD 1TB", SKU="SAM-SSD-005", Price=3200, StockQuantity=12, CategoryId=categories[0].Id, BrandId=brands[4].Id, SupplierId=suppliers[4].Id },
            new Product { Name="TP-Link Router", SKU="TPL-ROU-006", Price=1800, StockQuantity=18, CategoryId=categories[5].Id, BrandId=brands[5].Id, SupplierId=suppliers[5].Id },
            new Product { Name="HP Laser Printer", SKU="HP-PRI-007", Price=9500, StockQuantity=8, CategoryId=categories[2].Id, BrandId=brands[1].Id, SupplierId=suppliers[0].Id },
            new Product { Name="Dell Monitor 24", SKU="DEL-MON-008", Price=7200, StockQuantity=14, CategoryId=categories[0].Id, BrandId=brands[0].Id, SupplierId=suppliers[1].Id },
            new Product { Name="Lenovo Keyboard", SKU="LEN-KEY-009", Price=900, StockQuantity=30, CategoryId=categories[4].Id, BrandId=brands[2].Id, SupplierId=suppliers[2].Id },
            new Product { Name="Office Chair", SKU="OFF-CHA-010", Price=4800, StockQuantity=7, CategoryId=categories[3].Id, BrandId=brands[3].Id, SupplierId=suppliers[3].Id },
            new Product { Name="Samsung Tablet", SKU="SAM-TAB-011", Price=14500, StockQuantity=11, CategoryId=categories[0].Id, BrandId=brands[4].Id, SupplierId=suppliers[4].Id },
            new Product { Name="TP-Link Switch", SKU="TPL-SWI-012", Price=2300, StockQuantity=2, CategoryId=categories[5].Id, BrandId=brands[5].Id, SupplierId=suppliers[5].Id }
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();
    }
}
