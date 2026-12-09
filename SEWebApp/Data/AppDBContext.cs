
using Microsoft.EntityFrameworkCore;
using SEWebApp.Models;

namespace SEWebApp.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options)
            : base(options)
        {
        }

        // The Recall Notice Database
        public DbSet<RecallNotice> RecallNotices { get; set; }

        // The Database for Staff Reports
        public DbSet<StaffReport> StaffReports { get; set; }

        // The Database for Customer Comments 
        public DbSet<CustomerComment> CustomerComments { get; set; }



    }
}
