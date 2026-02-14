using Microsoft.AspNetCore.Mvc;

public class contactController : Controller
{
    public IActionResult Index()
    {
        return View("index");
    }
}
