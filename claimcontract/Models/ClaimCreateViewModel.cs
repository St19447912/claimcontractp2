using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace claimcontract.Models
{
    public class ClaimCreateViewModel
    {
        [Required, Range(1, 12)]
        public int Month { get; set; }

        [Required, Range(2000, 2100)]
        public int Year { get; set; }

        [Required, Range(0.01, 500.00)]
        public decimal HoursWorked { get; set; }

        [Required, Range(0.01, 10000.00)]
        public decimal HourlyRate { get; set; }

        public string? Notes { get; set; }

        public IFormFile? Document { get; set; }
    }
}
