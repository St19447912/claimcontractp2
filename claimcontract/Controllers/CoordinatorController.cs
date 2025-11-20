using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using Microsoft.EntityFrameworkCore;
using claimcontract.Models;

namespace claimcontract.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionUserRole = "_UserRole";
        private const string SessionUserName = "_UserName";

        public CoordinatorController(ApplicationDbContext db)
        {
            _db = db;
        }

        private IActionResult AuthRedirectIfNotCoordinator()
        {
            var role = HttpContext.Session.GetString(SessionUserRole);
            if (role != "Coordinator") return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Dashboard()
        {
            var check = AuthRedirectIfNotCoordinator();
            if (check != null) return check;
            ViewBag.User = HttpContext.Session.GetString(SessionUserName) ?? "Coordinator";
            return View();
        }

        public IActionResult PendingClaims()
        {
            var check = AuthRedirectIfNotCoordinator();
            if (check != null) return check;

            var claims = _db.Claims
                .Where(c => c.Status == ClaimStatuses.Submitted)
                .Include(c => c.Attachments)
                .Include(c => c.Approvals)
                .OrderByDescending(c => c.SubmittedAt)
                .ToList();

            return View(claims);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Verify(int id, string decision, string? comment)
        {
            var check = AuthRedirectIfNotCoordinator();
            if (check != null) return check;

            var claim = _db.Claims.Include(c => c.Approvals).FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            if (decision == "Verify")
            {
                claim.Status = ClaimStatuses.Verified;
            }
            else
            {
                claim.Status = ClaimStatuses.Rejected;
            }

            claim.Approvals.Add(new Approval
            {
                ClaimId = claim.Id,
                Decision = decision,
                Comment = comment ?? "",
                ApproverName = HttpContext.Session.GetString("_UserName") ?? "Coordinator",
                ApproverRole = "Coordinator",
                DecidedAt = DateTime.UtcNow
            });

            _db.SaveChanges();
            return RedirectToAction(nameof(PendingClaims));
        }
    }
}
