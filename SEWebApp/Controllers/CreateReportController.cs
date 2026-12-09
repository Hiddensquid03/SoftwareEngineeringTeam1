// Controller for the page where a Staff member writes the Report for the selected Recall Notice
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SEWebApp.Models;
using SEWebApp.Data;

namespace SEWebApp.Controllers
{

    // Creates a class called CreateReportController that inherits from the Controller class
    public class CreateReportController : Controller
    {
        private readonly AppDBContext _context;

        public CreateReportController(AppDBContext context)
        {
            _context = context;
        }

        // Method to fetch & then display the Create Report page
        [HttpGet]
        public async Task<IActionResult> Index(string recallNumber)
        {
            if (string.IsNullOrWhiteSpace(recallNumber))
            {
                return BadRequest("Invalid Recall Number!");
            }

            // Fetches a specific Recall Notice from the Database, based on the
            // provided Recall Number
            var recallNotice = await _context.RecallNotices
                .FirstOrDefaultAsync(r => r.RECALL_NUMBER == recallNumber);

            if (recallNotice == null)
            {
                return NotFound("Recall Notice: " + recallNumber + " not found!");
            }

            // Creates a new instance of CreateReportViewModel to fetch only
            // the relevant information from the Database
            var model = new CreateReportViewModel
            {
                RECALL_NUMBER = recallNotice.RECALL_NUMBER,
                FIRM_NAME = recallNotice.FIRM_NAME,
                TRADE_NAME = recallNotice.TRADE_NAME,
                PRODUCT_DESCRIPTION = recallNotice.PRODUCT_DESCRIPTION,
                MANUFACTURER_RECALL_REASON = recallNotice.MANUFACTURER_RECALL_REASON
            };

            return View(model);
        }

        // Method for saving a report as a Draft
        [HttpPost]
        public async Task<IActionResult> SaveDraft(CreateReportViewModel model)
        {
            // Ensures that the Recall Number is not null or empty,
            // returns a Bad Request if it is
            if (string.IsNullOrWhiteSpace(model.RECALL_NUMBER))
            {
                return BadRequest("Invalid Recall Number!");
            }

            var recallNotice = await _context.RecallNotices
                .FirstOrDefaultAsync(r => r.RECALL_NUMBER == model.RECALL_NUMBER);

            if (recallNotice == null)
            {
                return NotFound("Recall Notice: " + model.RECALL_NUMBER + " not found!");
            }

            // ? Declares that the variable can be null, is the same for the method that
            // sends a Report to the Customer
            StaffReport? report;

            if (model.ReportID > 0)
            {
                report = await _context.StaffReports
                    .FirstOrDefaultAsync(r => r.ReportID == model.ReportID);

                if (report == null)
                {
                    return NotFound("Report not found!");
                }
            }
            else
            {
                report = new StaffReport
                {
                    DateCreated = DateTime.Now
                };

                _context.StaffReports.Add(report);
            }

            // Assigns the relevant values to the Report object,
            // and sets the Status to "Draft"
            report.RECALL_NUMBER = model.RECALL_NUMBER;
            report.ReportText = model.ReportText;
            report.Status = "Draft";
            report.LastModified = DateTime.Now;

            // Saves the changes to the Database
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "SavedDraftList");
        }

        // Method for opening an existing Draft
        [HttpGet]
        public async Task<IActionResult> EditDraft(int reportID)
        {
            // Searches the Staff Reports Database using the provided ReportID, and checks if it is a Draft
            var report = await _context.StaffReports
                .FirstOrDefaultAsync(r => r.ReportID == reportID);

            // Checks if it exists, and if it is a Draft
            if (report == null || report.Status != "Draft")
            {
                return NotFound("Draft not found!");
            }

            var recallNotice = await _context.RecallNotices
                .FirstOrDefaultAsync(r => r.RECALL_NUMBER == report.RECALL_NUMBER);

            if (recallNotice == null)
            {
                return NotFound("Recall Notice not found!");
            }

            // Creates a new instance of CreateReportViewModel,
            // to fetch the relevant information from the 2 Databases
            var model = new CreateReportViewModel
            {
                ReportID = report.ReportID,
                RECALL_NUMBER = recallNotice.RECALL_NUMBER,
                FIRM_NAME = recallNotice.FIRM_NAME,
                TRADE_NAME = recallNotice.TRADE_NAME,
                PRODUCT_DESCRIPTION = recallNotice.PRODUCT_DESCRIPTION,
                MANUFACTURER_RECALL_REASON = recallNotice.MANUFACTURER_RECALL_REASON,
                ReportText = report.ReportText
            };

            return View("Index", model);
        }

        // Method to send a Report to the Customer
        [HttpPost]
        public async Task<IActionResult> SendToCustomer(CreateReportViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.RECALL_NUMBER))
            {
                return BadRequest("Invalid Recall Number!");
            }

            var recallNotice = await _context.RecallNotices
                .FirstOrDefaultAsync(r => r.RECALL_NUMBER == model.RECALL_NUMBER);

            if (recallNotice == null)
            {
                return NotFound("Recall Notice: " + model.RECALL_NUMBER + " not found!");
            }

            StaffReport? report;

            // Checks if the Report already exists
            if (model.ReportID > 0)
            {
                report = await _context.StaffReports
                    .FirstOrDefaultAsync(r => r.ReportID == model.ReportID);

                if (report == null)
                {
                    return NotFound("Report not found!");
                }
            }
            else
            // Creates a new Report if it doesn't exist
            {
                report = new StaffReport
                {
                    DateCreated = DateTime.Now
                };

                _context.StaffReports.Add(report);
            }
            // Same as before, except sets the Status to "Sent"
            report.RECALL_NUMBER = model.RECALL_NUMBER;
            report.ReportText = model.ReportText;
            report.Status = "Sent";
            report.LastModified = DateTime.Now;

            await _context.SaveChangesAsync();

            // Redirects the user to the main Staff Page after they send the Report to the Customer
            return RedirectToAction("Index", "Staff");
        }

        [HttpPost]
        public IActionResult CustomerNotice()
        {
            return RedirectToAction("Index", "CustomerNotice");
        }

        [HttpGet]
        public IActionResult CustomerDetails()
        {
            return RedirectToAction("Index", "Staff");
        }
    }
}

