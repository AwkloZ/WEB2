using System.Diagnostics;
using Lab2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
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
            return View();
        }


         public IActionResult adduser ()
        {

            return View();
        }
        [HttpPost]
        public IActionResult adduser(string fname, string lname, string email, string education, string gender, bool married)
        {
            string mg = fname + " " + lname + " ";
            mg += email + " ";
            mg += education + " ";
            mg += gender + " ";
            mg += "Married: " + married;
            ViewData["detail"] = mg;
            return View();
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
