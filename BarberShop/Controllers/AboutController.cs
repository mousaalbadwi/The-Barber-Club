using Microsoft.AspNetCore.Mvc;

namespace BarberShop.Web.Controllers;

public class AboutController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
