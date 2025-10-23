namespace claimcontract.Models
{
    public class Approval
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string Decision { get; set; } = null!;
        public string Comment { get; set; } = null!;
        public string ApproverName { get; set; } = null!;
        public string ApproverRole { get; set; } = null!;
        public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
    }
}
