using System;
using System.ComponentModel.DataAnnotations;

namespace ContractClaimSystem.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Required]
        [Range(0, 200)]
        public double HoursWorked { get; set; }

        [Required]
        [Range(0, 1000)]
        public double HourlyRate { get; set; }

        public double TotalPayment { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime SubmittedOn { get; set; } = DateTime.Now;
    }
}
