using Microsoft.EntityFrameworkCore;
using MyClaim = claimcontract.Models.Claim;
using MyAttachment = claimcontract.Models.Attachment;

namespace claimcontract.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<claimcontract.Models.User> Users { get; set; } = null!;
        public DbSet<MyClaim> Claims { get; set; } = null!;
        public DbSet<MyAttachment> Attachments { get; set; } = null!;
        public DbSet<claimcontract.Models.Approval> Approvals { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for Claim entity
            modelBuilder.Entity<MyClaim>(entity =>
            {
                entity.Property(e => e.HourlyRate).HasPrecision(18, 2);
                entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
                entity.Property(e => e.TotalHours).HasPrecision(18, 2);
            });

            // Seed demo users (including HR)
            modelBuilder.Entity<claimcontract.Models.User>().HasData(
                new claimcontract.Models.User { Id = 1, Username = "lecturer1", Password = "1234", Name = "Lecturer One", Role = "Lecturer", StaffNumber = "L001" },
                new claimcontract.Models.User { Id = 2, Username = "coord1", Password = "1234", Name = "Coordinator One", Role = "Coordinator", StaffNumber = "C001" },
                new claimcontract.Models.User { Id = 3, Username = "manager1", Password = "1234", Name = "Manager One", Role = "Manager", StaffNumber = "M001" },
                new claimcontract.Models.User { Id = 4, Username = "hr1", Password = "1234", Name = "HR One", Role = "HR", StaffNumber = "H001" }
            );

        }
    }
}
