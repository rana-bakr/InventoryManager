using Microsoft.AspNetCore.Mvc;
namespace InventoryManager.Controllers;
public class BrandsController : Controller
{
    public IActionResult Index() => View();
}
