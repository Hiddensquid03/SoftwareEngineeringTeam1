
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Data;
using SEWebApp.Models;
using SEWebApp.Services;


namespace SEWebApp.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller

    {
        private readonly AppDBContext _context;

        public CustomerController(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? search, string sort = "newest")
        {

            // Get all reports that staff have sent to customers.
            var reports = await _context.StaffReports
                .AsNoTracking()
                .Where(r => r.Status == "Sent")
                .ToListAsync();



            var recalls = await _context.RecallNotices
                .AsNoTracking()
                .ToListAsync();

            var commentCounts = await _context.CustomerComments
    .GroupBy(c => c.StaffReportId)
    .Select(g => new
    {
        StaffReportId = g.Key,
        Count = g.Count()
    })
    .ToDictionaryAsync(x => x.StaffReportId, x => x.Count);

            var notices = reports.Select(report =>
            {
                var recall = recalls.FirstOrDefault(r =>
                    r.RECALL_NUMBER == report.RECALL_NUMBER);

                return new CustomerNoticeViewModel
                {
                    Id = report.ReportID,
                    RecallNumber = report.RECALL_NUMBER,
                    Title = recall?.TRADE_NAME
                        ?? report.RECALL_NUMBER,
                    Manufacturer = recall?.FIRM_NAME
                        ?? "Manufacturer unavailable",
                    NoticeDate = report.DateCreated,
                    CommentCount = commentCounts.TryGetValue(
    report.ReportID, out var count) ? count : 0,
                    Description = recall?.PRODUCT_DESCRIPTION
                        ?? "Device information unavailable",
                    ReportText = report.ReportText
                };
            }).ToList();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                notices = notices.Where(n =>
                    n.Title.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    n.Manufacturer.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            // Sorting
            notices = (sort ?? "newest").ToLowerInvariant() switch
            {
                "oldest" => notices
                    .OrderBy(n => n.NoticeDate)
                    .ToList(),

                "comments" => notices
                    .OrderByDescending(n => n.CommentCount)
                    .ToList(),

                "alphabetical" => notices
                    .OrderBy(n => n.Title)
                    .ToList(),

                _ => notices
                    .OrderByDescending(n => n.NoticeDate)
                    .ToList()
            };

            ViewBag.Search = search;
            ViewBag.Sort = sort;

            return View(notices);
        }

        public async Task<IActionResult> Details(int id)
        {


            var report = await _context.StaffReports
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.ReportID == id &&
                    r.Status == "Sent");




            if (report == null)
            {
                return NotFound();
            }

            var recall = await _context.RecallNotices
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.RECALL_NUMBER == report.RECALL_NUMBER);
           
            var comments = await _context.CustomerComments
    .AsNoTracking()
    .Where(c => c.StaffReportId == report.ReportID)

.OrderBy(c => c.CreatedAt)
.ThenBy(c => c.CustomerCommentId)

    .ToListAsync();


            var device = new CustomerNoticeViewModel
            {
                Id = report.ReportID,
                RecallNumber = report.RECALL_NUMBER,
                Title = recall?.TRADE_NAME
                    ?? report.RECALL_NUMBER,
                Manufacturer = recall?.FIRM_NAME
                    ?? "Manufacturer unavailable",
                NoticeDate = report.DateCreated,
                CommentCount = await _context.CustomerComments
    .CountAsync(c => c.StaffReportId == report.ReportID),
                Description = recall?.PRODUCT_DESCRIPTION
                    ?? "Device information unavailable",
                ReportText = report.ReportText,
                Comments = comments
            };

            return View(device);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(
            int id, string? commentText)
        {
            // Check that the staff report exists and was sent.


            bool reportExists = await _context.StaffReports
                .AnyAsync(r =>
                    r.ReportID == id &&
                    r.Status == "Sent");



            if (!reportExists)
            {
                return NotFound();
            }

            // Check that the customer entered a valid comment.
            string comment = commentText?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(comment) ||
                comment.Length > 2000)
            {
                TempData["CommentError"] =
                    "Please enter a comment of up to 2000 characters.";

                return RedirectToAction("Details", new { id });
            }

            // Create a new customer comment.
            var newComment = new CustomerComment
            {
                StaffReportId = id,
                CommentText = comment,
                CreatedAt = DateTime.UtcNow
            };

            // Save the comment using Entity Framework Core.
            _context.CustomerComments.Add(newComment);

            await _context.SaveChangesAsync();

            TempData["CommentSuccess"] =
                "Your comment has been saved successfully.";

            return RedirectToAction("Details", new { id });


        }


        public async Task<IActionResult> DownloadPdf(int id)
        {
            // Get the staff report.
            var report = await _context.StaffReports
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.ReportID == id &&
                    r.Status == "Sent");

            if (report == null)
            {
                return NotFound();
            }

            // Get the related medical device information.
            var recall = await _context.RecallNotices
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.RECALL_NUMBER == report.RECALL_NUMBER);

            // Get saved comments, newest first.
            var comments = await _context.CustomerComments
                .AsNoTracking()
                .Where(c => c.StaffReportId == report.ReportID)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.CustomerCommentId)
                .ToListAsync();

            // Prepare the information for the PDF.
            var model = new CustomerNoticeViewModel
            {
                Id = report.ReportID,
                RecallNumber = report.RECALL_NUMBER,
                Title = recall?.TRADE_NAME ?? report.RECALL_NUMBER,
                Manufacturer = recall?.FIRM_NAME
                    ?? "Manufacturer unavailable",
                NoticeDate = report.DateCreated,
                Description = recall?.PRODUCT_DESCRIPTION
                    ?? "Device information unavailable",
                ReportText = report.ReportText,
                CommentCount = comments.Count,
                Comments = comments
            };

            // Generate the PDF using QuestPDF.
            byte[] pdfBytes = CustomerPdfService.Generate(model);

            // Download the generated PDF.
            return File(
                pdfBytes,
                "application/pdf",
                $"ANDtr_Recall_Report_{id}.pdf");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            // Find the comment in the database.
            var comment = await _context.CustomerComments
                .FirstOrDefaultAsync(c =>
                    c.CustomerCommentId == commentId);

            if (comment == null)
            {
                return NotFound();
            }

            // Only allow changes to comments on sent reports.
            bool reportExists = await _context.StaffReports
                .AnyAsync(r =>
                    r.ReportID == comment.StaffReportId &&
                    r.Status == "Sent");

            if (!reportExists)
            {
                return NotFound();
            }

            int reportId = comment.StaffReportId;

            // Delete the comment from SQL Server.
            _context.CustomerComments.Remove(comment);
            await _context.SaveChangesAsync();

            TempData["CommentSuccess"] =
                "Comment deleted successfully.";

            return RedirectToAction("Details", new { id = reportId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOutCustomer()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }


    }
}
