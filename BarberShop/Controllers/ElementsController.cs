using Microsoft.AspNetCore.Mvc;

namespace BarberShop.Web.Controllers;

public class ElementsController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
