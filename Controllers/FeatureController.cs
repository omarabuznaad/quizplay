using Microsoft.AspNetCore.Mvc;

public class FeatureController : Controller
{
    public IActionResult Index()
    {
        return View("index");
    }
}
