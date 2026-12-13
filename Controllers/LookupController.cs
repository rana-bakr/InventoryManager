using InventoryManager.Data;
using InventoryManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

// AJAX endpoints shared by Categories and Brands.
public class LookupController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> List(string type, string? search, int page = 1)
    {
        page = Math.Max(1, page);
        if (type == "categories")
        {
            var q = db.Categories.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search));
            var count = await q.CountAsync();
            var rows = await q.OrderBy(x => x.Name).ThenBy(x => x.Id).Skip((page - 1) * 5).Take(5).ToListAsync();
            return PartialView("_CategoryRows", new LookupPage<Category>(rows, count, page, search));
        }
        if (type == "brands")
        {
            var q = db.Brands.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search));
            var count = await q.CountAsync();
            var rows = await q.OrderBy(x => x.Name).ThenBy(x => x.Id).Skip((page - 1) * 5).Take(5).ToListAsync();
            return PartialView("_BrandRows", new LookupPage<Brand>(rows, count, page, search));
        }
        return BadRequest();
    }

    [HttpGet]
    public async Task<IActionResult> Form(string type, int? id, string mode = "Edit")
    {
        if (type == "categories")
        {
            var item = id.HasValue ? await db.Categories.FindAsync(id) : new Category();
            if (item == null) return NotFound();
            ViewBag.Type = type; ViewBag.Mode = mode;
            return PartialView("_CategoryForm", item);
        }
        if (type == "brands")
        {
            var item = id.HasValue ? await db.Brands.FindAsync(id) : new Brand();
            if (item == null) return NotFound();
            ViewBag.Type = type; ViewBag.Mode = mode;
            return PartialView("_BrandForm", item);
        }
        return BadRequest();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(Category model)
    {
        if (await db.Categories.AnyAsync(x => x.Name == model.Name && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "This category name already exists.");
        if (!ModelState.IsValid) { ViewBag.Type = "categories"; ViewBag.Mode = model.Id == 0 ? "Create" : "Edit"; return PartialView("_CategoryForm", model); }
        if (model.Id == 0) db.Categories.Add(model); else db.Categories.Update(model);
        await db.SaveChangesAsync();
        return Json(new { success = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBrand(Brand model)
    {
        if (await db.Brands.AnyAsync(x => x.Name == model.Name && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "This brand name already exists.");
        if (!ModelState.IsValid) { ViewBag.Type = "brands"; ViewBag.Mode = model.Id == 0 ? "Create" : "Edit"; return PartialView("_BrandForm", model); }
        if (model.Id == 0) db.Brands.Add(model); else db.Brands.Update(model);
        await db.SaveChangesAsync();
        return Json(new { success = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string type, int id)
    {
        try
        {
            if (type == "categories") { var x = await db.Categories.FindAsync(id); if (x == null) return NotFound(); db.Categories.Remove(x); }
            else if (type == "brands") { var x = await db.Brands.FindAsync(id); if (x == null) return NotFound(); db.Brands.Remove(x); }
            else return BadRequest();
            await db.SaveChangesAsync();
            return Json(new { success = true });
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { success = false, message = "Cannot delete this record because products are linked to it." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(string type, int id)
    {
        if (type == "categories") { var x = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id); return x == null ? NotFound() : PartialView("_CategoryDetails", x); }
        if (type == "brands") { var x = await db.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id); return x == null ? NotFound() : PartialView("_BrandDetails", x); }
        return BadRequest();
    }
}

public record LookupPage<T>(IReadOnlyList<T> Items, int TotalCount, int Page, string? Search)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / 5d);
}
