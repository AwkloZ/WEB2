using System.Diagnostics;
using lab_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["xx"] = 66;
            ViewBag.yy = 77;
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.Special = new List<string>
            {

             "IS" , "CS" , "CE" ,"DS"   

            };
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
