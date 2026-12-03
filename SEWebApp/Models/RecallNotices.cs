// Model for the Recall Notices in our copy of the provided Database
using System.ComponentModel.DataAnnotations;

namespace SEWebApp.Models
{
    public class RecallNotice
    {
        [Key]
        // This column is unique for each Notice in the Database, so is used as the Primary Key
        public string RECALL_NUMBER { get; set; } = "";

        // All 13 columns from the provided excel Database
        // In the same order that they appear in the Database (except for Recall Number),
        // so that they are displayed in mostly the same order in our program
        public string PRODUCT_CODE { get; set; } = "";
        public string PRODUCT_CODE_NAME { get; set; } = "";
        public string REGULATION_NUMBER { get; set; } = "";
        public string PRODUCT_DESCRIPTION { get; set; } = "";
        public string TRADE_NAME { get; set; } = "";
        public string RECALL_CLASS { get; set; } = "";
        public string CENTER_CLASSIFICATION_DT { get; set; } = "";
        public string POSTED_INTERNET_DT { get; set; } = "";
        public string TERMINATION_DT { get; set; } = "";
        public string FEI_NUMBER { get; set; } = "";
        public string FIRM_NAME { get; set; } = "";
        public string MANUFACTURER_RECALL_REASON { get; set; } = "";
    }
}