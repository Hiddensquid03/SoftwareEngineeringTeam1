
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Data;
using SEWebApp.Models;

namespace SEWebApp.Controllers
{
    public class StaffDraftListController : Controller
    {
        private readonly AppDBContext _context;

        public StaffDraftListController(AppDBContext context)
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
