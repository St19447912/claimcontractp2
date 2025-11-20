using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using Microsoft.EntityFrameworkCore;
using claimcontract.Models;

namespace claimcontract.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionUserRole = "_UserRole";
        private const string SessionUserName = "_UserName";

        public ManagerController(ApplicationDbContext db)
        {
            _db = db;
        }

        private IActionResult AuthRedirectIfNotManager()
        {
            var role = HttpContext.Session.GetString(SessionUserRole);
            if (role != "Manager") return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Dashboard()
        {
            var check = AuthRedirectIfNotManager();
            if (check != null) return check;
            ViewBag.User = HttpContext.Session.GetString(SessionUserName) ?? "Manager";
            return View();
        }

        public IActionResult VerifiedClaims()
        {
            var check = AuthRedirectIfNotManager();
            if (check != null) return check;

            var claims = _db.Claims
                .Where(c => c.Status == ClaimStatuses.Verified)
                .Include(c => c.Attachments)
                .Include(c => c.Approvals)
                .OrderByDescending(c => c.SubmittedAt)
                .ToList();

            return View(claims);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decide(int id, string decision, string? comment)
        {
            var check = AuthRedirectIfNotManager();
            if (check != null) return check;

            var claim = _db.Claims.Include(c => c.Approvals).FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            claim.Status = decision == "Approve" ? ClaimStatuses.Approved : ClaimStatuses.Rejected;

            claim.Approvals.Add(new Approval
            {
                ClaimId = claim.Id,
                Decision = decision,
                Comment = comment ?? "",
                ApproverName = HttpContext.Session.GetString("_UserName") ?? "Manager",
                ApproverRole = "Manager",
                DecidedAt = DateTime.UtcNow
            });

            _db.SaveChanges();
            return RedirectToAction(nameof(VerifiedClaims));
        }
    }
}
