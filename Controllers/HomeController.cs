using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using quizplay3.Models;

namespace quizplay3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET: / or /Home/Index
        public IActionResult Index()
        {
            // ????? ????? ????? ???? ????? ?? ?? View ??? ViewBag
            ViewBag.Title = "Welcome to QuizPlay";
            ViewBag.Subtitle = "Practice debugging, trace output and code ordering games. Please sign in to start.";
            return View();
        }

        // Redirect helper to open the games menu directly
        public IActionResult ExploreGames()
        {
            return RedirectToAction("StartGame", "Games");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var model = new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
            return View(model);
        }
    }
}
