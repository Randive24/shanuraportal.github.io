using Microsoft.EntityFrameworkCore;
using ShanuraPortal.Core.Entities;

namespace ShanuraPortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<IouRequest> IouRequests { get; set; }
        public DbSet<JobLog> JobLogs { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceCharge> InvoiceCharges { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IouRequest>(entity =>
            {
                // entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Status).HasDefaultValue("Pending");
            });
        }
    }
}
