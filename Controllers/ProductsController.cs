using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class ProductsController(ApplicationDbContext db) : Controller
{
    private async Task LoadLookups()
    {
        ViewBag.Categories = new SelectList(await db.Categories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        ViewBag.Brands = new SelectList(await db.Brands.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        ViewBag.Suppliers = new SelectList(await db.Suppliers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, int? supplierId, int page = 1)
    {
        page = Math.Max(1, page);
        var query = db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Brand).Include(p => p.Supplier).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.SKU.Contains(search));
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        if (supplierId.HasValue) query = query.Where(p => p.SupplierId == supplierId);

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / 5d);
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var items = await query.OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Skip((page - 1) * 5).Take(5).ToListAsync();

        ViewBag.Categories = new SelectList(await db.Categories.AsNoTracking().ToListAsync(), "Id", "Name", categoryId);
        ViewBag.Suppliers = new SelectList(await db.Suppliers.AsNoTracking().ToListAsync(), "Id", "Name", supplierId);
        ViewBag.Search = search; ViewBag.CategoryId = categoryId; ViewBag.SupplierId = supplierId;
        return View(new PagedResult<Product> { Items = items, Page = page, TotalCount = total });
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Products.AsNoTracking().Include(p => p.Category).Include(p => p.Brand).Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLookups();
        return View(new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (await db.Products.AnyAsync(p => p.SKU == product.SKU))
            ModelState.AddModelError(nameof(product.SKU), "This SKU already exists.");
        if (!await db.Categories.AnyAsync(x => x.Id == product.CategoryId)) ModelState.AddModelError(nameof(product.CategoryId), "Select a valid category.");
        if (!await db.Brands.AnyAsync(x => x.Id == product.BrandId)) ModelState.AddModelError(nameof(product.BrandId), "Select a valid brand.");
        if (!await db.Suppliers.AnyAsync(x => x.Id == product.SupplierId)) ModelState.AddModelError(nameof(product.SupplierId), "Select a valid supplier.");
        if (!ModelState.IsValid) { await LoadLookups(); return View(product); }
        db.Products.Add(product); await db.SaveChangesAsync();
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item == null) return NotFound();
        await LoadLookups(); return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return BadRequest();
        if (await db.Products.AnyAsync(p => p.SKU == product.SKU && p.Id != id))
            ModelState.AddModelError(nameof(product.SKU), "This SKU already exists.");
        if (!ModelState.IsValid) { await LoadLookups(); return View(product); }
        db.Update(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", "Could not save changes. Check related records."); await LoadLookups(); return View(product); }
        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item == null) return NotFound();
        db.Products.Remove(item); await db.SaveChangesAsync();
        TempData["Success"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
