using Microsoft.EntityFrameworkCore;
using claimcontract.Data;
using claimcontract.Models;
using Xunit;

namespace claimcontract.Tests
{
    public class ClaimDbTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public void Can_Add_Claim_To_Database()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var claim = new Claim { LecturerId = 1, TotalHours = 5, HourlyRate = 100, TotalAmount = 500, Status = "Submitted" };

            // Act
            db.Claims.Add(claim);
            db.SaveChanges();

            // Assert
            var saved = db.Claims.FirstOrDefault(c => c.LecturerId == 1);
            Assert.NotNull(saved);
            Assert.Equal(500, saved.TotalAmount);
        }
    }
}
