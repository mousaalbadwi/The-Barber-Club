using Microsoft.AspNetCore.Mvc;

namespace BarberShop.Web.Controllers;

public class ServicesController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
