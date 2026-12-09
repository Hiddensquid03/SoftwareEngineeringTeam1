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

        public async Task<IActionResult> Index(string? sortOrder, string? search)
        {
            var notices = _context.RecallNotices.AsQueryable();

            // SEARCH FILTER
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                notices = notices.Where(n =>
                    n.PRODUCT_CODE_NAME.Contains(search) ||
                    n.PRODUCT_CODE.Contains(search) ||
                    n.FIRM_NAME.Contains(search) ||
                    n.RECALL_NUMBER.Contains(search) ||
                    n.RECALL_CLASS.Contains(search) ||
                    n.TERMINATION_DT.Contains(search));
            }

            ViewBag.Search = search;

            // SORTING
            switch (sortOrder)
            {
                case "product_asc":
                    notices = notices.OrderBy(n => n.PRODUCT_CODE);
                    break;

                case "product_desc":
                    notices = notices.OrderByDescending(n => n.PRODUCT_CODE);
                    break;

                case "date_asc":
                    notices = notices.OrderBy(n =>
                        n.TERMINATION_DT.Substring(
                            n.TERMINATION_DT.Length - 4, 4));
                    break;

                case "date_desc":
                    notices = notices.OrderByDescending(n =>
                        n.TERMINATION_DT.Substring(
                            n.TERMINATION_DT.Length - 4, 4));
                    break;

                default:
                    notices = notices.OrderBy(n => n.PRODUCT_CODE);
                    sortOrder = "product_asc";
                    break;
            }

            ViewBag.SortOrder = sortOrder;

            return View(await notices.ToListAsync());
        }

        [HttpGet]
        public IActionResult CustomerNotice()
        {
            return RedirectToAction("Index", "CustomerNotice");
        }

        [HttpGet]
        public IActionResult StaffDashboard()
        {
            return RedirectToAction("Index", "Staff");
        }

        [HttpGet]
        public IActionResult StaffList()
        {
            return RedirectToAction("Index", "SavedDraftListController");
        }
    }
}