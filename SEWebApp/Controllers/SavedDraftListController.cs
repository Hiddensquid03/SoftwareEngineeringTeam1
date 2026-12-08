
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Data;
using SEWebApp.Models;

namespace SEWebApp.Controllers
{
    public class SavedDraftListController : Controller
    {
        private readonly AppDBContext _context;

        public SavedDraftListController(AppDBContext context)
        {
            _context = context;
        }

        // Display all saved staff drafts
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var drafts = await _context.StaffReports
                .AsNoTracking()
                .Where(r => r.Status == "Draft")
                .OrderByDescending(r => r.LastModified)
                .ToListAsync();

            return View(drafts);
        }
    }
}

