using System;
using System.ComponentModel.DataAnnotations;

namespace claimcontract.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Hours worked must be between 1 and 1000.")]
        public double HoursWorked { get; set; }

        [Required]
        [Range(0, 10000, ErrorMessage = "Hourly rate must be positive.")]
        public double HourlyRate { get; set; }

        [Display(Name = "Total Payment")]
        public double TotalPayment => HoursWorked * HourlyRate;

        public bool IsApproved { get; set; } = false;
    }
}
