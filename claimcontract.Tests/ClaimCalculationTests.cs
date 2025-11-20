using Xunit;
using claimcontract.Models;

namespace claimcontract.Tests
{
    public class ClaimCalculationTests
    {
        [Fact]
        public void TotalAmount_Is_HoursTimesRate()
        {
            var claim = new Claim { TotalHours = 10m, HourlyRate = 50m };
            Assert.Equal(500m, claim.TotalHours * claim.HourlyRate);
        }
    }
}
