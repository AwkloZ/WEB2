using Microsoft.AspNetCore.Mvc;
using lab4.Data;
using Microsoft.EntityFrameworkCore; // Needed for FromSqlRaw and FirstOrDefaultAsync
using System.Diagnostics;
using System.Threading.Tasks; // Ensure this is available for async/await

namespace lab7.Controllers
{
    public class HomeController : Controller
    {
        private readonly Lab7Context _context;

        // FIX 1: Add the constructor to initialize _context
        public HomeController(Lab7Context context)
        {
            _context = context;
        }

        public IActionResult searchall()
        {
            // You had a redundant block here, simplified it
            return View(new book());
        }

        [HttpPost]
        public async Task<IActionResult> SearchAll(string tit)
        {
            // FIX 2: Added the parameter array {0} to correctly use FromSqlRaw
            var bkItems = await _context.book
                .FromSqlRaw("SELECT * FROM book WHERE title = {0}", tit)
                .FirstOrDefaultAsync();

            return View(bkItems);
        }
    }

    // FIX 3: Remove the confusing internal class that can conflict with the field name
    // internal class _context 
    // {
    // }
}