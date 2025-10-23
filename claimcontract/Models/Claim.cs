using System.ComponentModel.DataAnnotations;

namespace claimcontract.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public int LecturerId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalHours { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Submitted";
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public List<Attachment> Attachments { get; set; } = new();
        public List<Approval> Approvals { get; set; } = new();
    }
}
