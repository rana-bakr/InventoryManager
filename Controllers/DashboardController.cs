using InventoryManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await db.Products.CountAsync();
        ViewBag.SupplierCount = await db.Suppliers.CountAsync();
        ViewBag.CategoryCount = await db.Categories.CountAsync();
        ViewBag.BrandCount = await db.Brands.CountAsync();

        var lowStock = await db.Products.AsNoTracking()
            .Where(p => p.StockQuantity <= 5)
            .OrderBy(p => p.StockQuantity).ThenBy(p => p.Id)
            .Take(5)
            .ToListAsync();

        return View(lowStock);
    }
}
