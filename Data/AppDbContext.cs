using HSMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<Inspector> Inspectors { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<InspectionReport> InspectionReports { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<Procurement> Procurements { get; set; }
        public DbSet<Dispatch> Dispatches { get; set; }
        public DbSet<JobReport> JobReports { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<FollowUp> FollowUps { get; set; }

    }
}