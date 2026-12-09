using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Data;

namespace SEWebApp.Controllers
{
    public class StaffDraftsController : Controller
    {
        private readonly AppDBContext _context;

        public StaffDraftsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: /StaffDrafts?search=...
        // Lists every report the staff member saved as a draft, newest first,
        // so a draft can be picked up again from Create Report.
        public async Task<IActionResult> Index(string? search)
        {
            var drafts = _context.StaffReports
                .AsNoTracking()
                .Where(r => r.Status == "Draft");

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();

                drafts = drafts.Where(r =>
                    r.RECALL_NUMBER.Contains(term) ||
                    r.ReportText.Contains(term));
            }

            var list = await drafts
                .OrderByDescending(r => r.LastModified)
                .ToListAsync();

            ViewBag.Search = search;

            return View(list);
        }
    }
}
