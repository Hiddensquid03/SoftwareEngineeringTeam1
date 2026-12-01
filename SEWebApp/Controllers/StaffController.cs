// Staff List page - SEWebApp
// Owner: Arnav Singh
// Lists every recall notice from the database, with search and sorting, and
// lets a staff member select one to create a report from.
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Data;

namespace SEWebApp.Controllers
{
    public class StaffController : Controller
    {
        private readonly AppDBContext _context;

        public StaffController(AppDBContext context)
        {
            _context = context;
        }

        // GET: /Staff?search=...&sortOrder=...
        // Shows every recall notice from the database so a staff member can
        // search, sort and pick one to base a report on.
        public async Task<IActionResult> Index(string? search, string? sortOrder)
        {
            var query = _context.RecallNotices.AsNoTracking();

            // Search across the columns a staff member is likely to know.
            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();

                query = query.Where(n =>
                    n.RECALL_NUMBER.Contains(term) ||
                    n.PRODUCT_CODE.Contains(term) ||
                    n.PRODUCT_CODE_NAME.Contains(term) ||
                    n.TRADE_NAME.Contains(term) ||
                    n.FIRM_NAME.Contains(term));
            }

            // Load the matching rows first. Sorting is done in memory because
            // TERMINATION_DT is stored as text and some rows are blank or
            // incomplete - calling Substring on them in SQL would fail.
            var notices = await query.ToListAsync();

            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "product_asc" : sortOrder;

            notices = sortOrder switch
            {
                "product_desc" => notices
                    .OrderByDescending(n => n.PRODUCT_CODE)
                    .ToList(),

                "date_asc" => notices
                    .OrderBy(n => TryGetTerminationDate(n.TERMINATION_DT) ?? DateTime.MaxValue)
                    .ThenBy(n => n.PRODUCT_CODE)
                    .ToList(),

                "date_desc" => notices
                    .OrderByDescending(n => TryGetTerminationDate(n.TERMINATION_DT) ?? DateTime.MinValue)
                    .ThenBy(n => n.PRODUCT_CODE)
                    .ToList(),

                _ => notices
                    .OrderBy(n => n.PRODUCT_CODE)
                    .ToList()
            };

            // Keep the dropdown in step with what was actually applied.
            if (sortOrder is not ("product_desc" or "date_asc" or "date_desc"))
            {
                sortOrder = "product_asc";
            }

            ViewBag.Search = search;
            ViewBag.SortOrder = sortOrder;
            ViewBag.ResultCount = notices.Count;

            return View(notices);
        }

        // TERMINATION_DT is a text column in the FDA data set, normally
        // yyyyMMdd. Anything missing or unreadable is treated as "no date"
        // so a bad row cannot break the whole page.
        private static DateTime? TryGetTerminationDate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            value = value.Trim();

            if (value.Length == 8 &&
                DateTime.TryParseExact(
                    value,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime exactDate))
            {
                return exactDate;
            }

            if (DateTime.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

        [HttpPost]
        public IActionResult CustomerNotice()
        {
            return RedirectToAction("Index", "Customer");
        }

        [HttpGet]
        public IActionResult StaffDashboard()
        {
            return RedirectToAction("Index", "Staff");
        }
    }
}
