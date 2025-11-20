using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using System.Text;
using Microsoft.EntityFrameworkCore;
using claimcontract.Models;

namespace claimcontract.Controllers
{
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionUserRole = "_UserRole";
        private const string SessionUserName = "_UserName";

        public HRController(ApplicationDbContext db)
        {
            _db = db;
        }

        private IActionResult AuthRedirectIfNotHR()
        {
            var role = HttpContext.Session.GetString(SessionUserRole);
            if (role != "HR") return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Dashboard()
        {
            var check = AuthRedirectIfNotHR();
            if (check != null) return check;
            ViewBag.User = HttpContext.Session.GetString(SessionUserName) ?? "HR";
            var claims = _db.Claims
                .Where(c => c.Status == ClaimStatuses.Approved || c.Status == ClaimStatuses.HRProcessing)
                .Include(c => c.Attachments)
                .Include(c => c.Approvals)
                .OrderByDescending(c => c.SubmittedAt)
                .ToList();
            return View(claims);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsProcessing(int id)
        {
            var check = AuthRedirectIfNotHR();
            if (check != null) return check;
            var claim = _db.Claims.Find(id);
            if (claim == null) return NotFound();
            claim.Status = ClaimStatuses.HRProcessing;
            _db.SaveChanges();
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkAsPaid(int id)
        {
            var check = AuthRedirectIfNotHR();
            if (check != null) return check;
            var claim = _db.Claims.Find(id);
            if (claim == null) return NotFound();
            claim.Status = ClaimStatuses.Paid;
            _db.SaveChanges();
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public IActionResult GenerateMonthlyReport(int month, int year)
        {
            var check = AuthRedirectIfNotHR();
            if (check != null) return check;

            var records = _db.Claims
                .Where(c => c.Month == month && c.Year == year && (c.Status == ClaimStatuses.Approved || c.Status == ClaimStatuses.Paid))
                .Include(c => c.Attachments)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("ClaimId,LecturerId,Month,Year,Hours,Rate,Total,Status");

            foreach (var c in records)
            {
                sb.AppendLine($"{c.Id},{c.LecturerId},{c.Month},{c.Year},{c.TotalHours},{c.HourlyRate},{c.TotalAmount},{c.Status}");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            var fileName = $"CMCS_Report_{year}_{month:D2}.csv";
            return File(bytes, "text/csv", fileName);
        }
    }
}
