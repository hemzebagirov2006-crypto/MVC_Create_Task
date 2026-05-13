using _7may2026_FTB_DB_Task3.DAL;
using _7may2026_FTB_DB_Task3.Models;
using Microsoft.AspNetCore.Mvc;

namespace _7may2026_FTB_DB_Task3.Controllers
{
    public class HomeController : Controller
    {
        private DewiDbContext _context { get; }
        public HomeController(DewiDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Dewi> members = _context.members.ToList();
            return View(members);
        }
    }
}
