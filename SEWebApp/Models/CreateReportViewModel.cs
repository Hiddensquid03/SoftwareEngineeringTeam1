// Model for the page where a Staff member wrires the Report for the selected Recall Notice
namespace SEWebApp.Models
{
    public class CreateReportViewModel
    {
        // A Unique ReportId is generated for each Report
        public int ReportID { get; set; }

        // Relevant information taken from the database & displayed on the page for 
        // the Staff member while they write the Report
        public string RECALL_NUMBER { get; set; } = "";
        public string FIRM_NAME { get; set; } = "";
        public string TRADE_NAME { get; set; } = "";
        public string PRODUCT_DESCRIPTION { get; set; } = "";
        public string MANUFACTURER_RECALL_REASON { get; set; } = "";

        // The Report text that the Staff member writes
        public string ReportText { get; set; } = "";
    }
}
