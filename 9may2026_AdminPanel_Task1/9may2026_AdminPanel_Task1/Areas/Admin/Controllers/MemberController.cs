using _7may2026_FTB_DB_Task3.DAL;
using _7may2026_FTB_DB_Task3.Models;
using _9may2026_AdminPanel_Task1.Areas.Admin.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;

namespace _9may2026_AdminPanel_Task1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private DewiDbContext _context { get; }
        public MemberController(DewiDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.members);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateViewModel createVM)
        {
            if (!ModelState.IsValid)
            {
                return View(createVM);
            }
            Dewi newMember = new Dewi
            {
                ImageURL=createVM.ImageURL,
                Name=createVM.Name,
                Position=createVM.Position
            };
            await _context.members.AddAsync(newMember);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
