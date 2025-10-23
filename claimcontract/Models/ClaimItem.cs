using System;

namespace claimcontract.Models
{
    public class ClaimItem
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public Claim? Claim { get; set; }

        public DateTime WorkDate { get; set; } = DateTime.UtcNow;
        public decimal Hours { get; set; }
        public string Activity { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
