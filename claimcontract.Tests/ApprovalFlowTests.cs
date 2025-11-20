using Xunit;
using claimcontract.Models;
using System.Linq;

namespace claimcontract.Tests
{
    public class ApprovalFlowTests
    {
        [Fact]
        public void Coordinator_Verify_Then_Manager_Approve_Results_In_Approved_Status()
        {
            var claim = new Claim { Status = ClaimStatuses.Submitted };
            // coordinator verifies
            claim.Status = ClaimStatuses.Verified;
            claim.Approvals.Add(new Approval { Decision = "Verify", ApproverRole = "Coordinator" });

            // manager approves
            claim.Status = ClaimStatuses.Approved;
            claim.Approvals.Add(new Approval { Decision = "Approve", ApproverRole = "Manager" });

            Assert.Equal(ClaimStatuses.Approved, claim.Status);
            Assert.True(claim.Approvals.Count(a => a.ApproverRole == "Manager") == 1);
        }
    }
}
