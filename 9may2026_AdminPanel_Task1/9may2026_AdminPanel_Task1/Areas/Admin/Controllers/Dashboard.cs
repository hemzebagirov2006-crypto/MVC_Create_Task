using Microsoft.AspNetCore.Mvc;

namespace _9may2026_AdminPanel_Task1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class Dashboard : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
