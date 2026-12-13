using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class SuppliersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        page = Math.Max(1, page);
        var query = db.Suppliers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Name.Contains(search) || s.Email.Contains(search));
        var total = await query.CountAsync();
        var pages = (int)Math.Ceiling(total / 5d);
        if (pages > 0 && page > pages) page = pages;
        var items = await query.OrderBy(s => s.Name).ThenBy(s => s.Id).Skip((page - 1) * 5).Take(5).ToListAsync();
        ViewBag.Search = search;
        return View(new PagedResult<Supplier> { Items = items, Page = page, TotalCount = total });
    }

    public async Task<IActionResult> Details(int id)
    {
        var supplier = await db.Suppliers.AsNoTracking().Include(s => s.Products).FirstOrDefaultAsync(s => s.Id == id);
        return supplier == null ? NotFound() : View(supplier);
    }

    public IActionResult Create() => View(new Supplier());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Supplier supplier)
    {
        if (!ModelState.IsValid) return View(supplier);
        db.Suppliers.Add(supplier); await db.SaveChangesAsync();
        TempData["Success"] = "Supplier created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Suppliers.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Supplier supplier)
    {
        if (id != supplier.Id) return BadRequest();
        if (!ModelState.IsValid) return View(supplier);
        db.Update(supplier); await db.SaveChangesAsync();
        TempData["Success"] = "Supplier updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Suppliers.FindAsync(id);
        if (item == null) return NotFound();
        try { db.Suppliers.Remove(item); await db.SaveChangesAsync(); }
        catch (DbUpdateException) { TempData["Error"] = "Cannot delete this supplier because products are linked to it."; }
        if (TempData["Error"] == null) TempData["Success"] = "Supplier deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
