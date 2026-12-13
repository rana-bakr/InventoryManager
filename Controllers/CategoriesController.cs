using Microsoft.AspNetCore.Mvc;
namespace InventoryManager.Controllers;
public class CategoriesController : Controller
{
    public IActionResult Index() => View();
}
