using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Controllers
{
    /// <summary>
    /// Home Controller - Handles the home dashboard
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Home
        public IActionResult Index()
        {
            // Get total students count for dashboard
            int totalStudents = _context.Students.Count();
            ViewBag.TotalStudents = totalStudents;
            
            return View();
        }
    }
}
