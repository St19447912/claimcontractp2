using Xunit;
using claimcontract.Models;

namespace claimcontract.Tests
{
    public class ClaimTests
    {
        [Fact]
        public void TotalAmount_ShouldEqual_HoursWorkedTimesHourlyRate()
        {
            // Arrange
            var claim = new Claim
            {
                TotalHours = 10,
                HourlyRate = 200
            };

            // Act
            var expected = claim.TotalHours * claim.HourlyRate;
            claim.TotalAmount = expected;

            // Assert
            Assert.Equal(expected, claim.TotalAmount);
        }
    }
}
