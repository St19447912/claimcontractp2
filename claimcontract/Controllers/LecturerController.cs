using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using Microsoft.EntityFrameworkCore;
using MyClaim = claimcontract.Models.Claim;
using MyAttachment = claimcontract.Models.Attachment;
using claimcontract.Models;

namespace claimcontract.Controllers
{
    public class LecturerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        private const string SessionUserId = "_UserId";
        private const string SessionUserRole = "_UserRole";
        private const string SessionUserName = "_UserName";

        public LecturerController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private IActionResult AuthRedirectIfNotLecturer()
        {
            if (HttpContext.Session.GetString(SessionUserRole) != "Lecturer")
                return RedirectToAction("Login", "Account");
            return null!;
        }

        public IActionResult Dashboard()
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;
            ViewBag.User = HttpContext.Session.GetString(SessionUserName) ?? "Lecturer";
            return View();
        }

        [HttpGet]
        public IActionResult SubmitClaim()
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;
            return View(new ClaimCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitClaim(ClaimCreateViewModel model)
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // server rule: max monthly hours allowed
            const decimal MaxMonthlyHours = 200m;
            if (model.HoursWorked > MaxMonthlyHours)
            {
                ModelState.AddModelError(nameof(model.HoursWorked), $"Hours cannot exceed {MaxMonthlyHours} for one month.");
                return View(model);
            }

            var claim = new MyClaim
            {
                LecturerId = HttpContext.Session.GetInt32(SessionUserId) ?? 0,
                Month = model.Month,
                Year = model.Year,
                TotalHours = model.HoursWorked,
                HourlyRate = model.HourlyRate,
                TotalAmount = Math.Round(model.HoursWorked * model.HourlyRate, 2),
                Status = claimcontract.Models.ClaimStatuses.Submitted
            };

            if (model.Document != null && model.Document.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var unique = $"{Guid.NewGuid():N}_{Path.GetFileName(model.Document.FileName)}";
                var path = Path.Combine(uploads, unique);
                using var fs = new FileStream(path, FileMode.Create);
                model.Document.CopyTo(fs);

                claim.Attachments.Add(new MyAttachment
                {
                    FileName = model.Document.FileName,
                    FilePath = "/uploads/" + unique,
                    FileSize = model.Document.Length
                });
            }

            _db.Claims.Add(claim);
            _db.SaveChanges();
            TempData["Success"] = "Claim submitted successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public IActionResult ViewClaims()
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;

            var lecturerId = HttpContext.Session.GetInt32(SessionUserId) ?? 0;
            var claims = _db.Claims
                            .Include(c => c.Attachments)
                            .Where(c => c.LecturerId == lecturerId)
                            .ToList();

            return View(claims);
        }

        [HttpGet]
        public IActionResult UploadDocuments(int? claimId)
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;

            if (claimId == null) return RedirectToAction(nameof(Dashboard));

            var claim = _db.Claims
                           .Include(c => c.Attachments)
                           .FirstOrDefault(c => c.Id == claimId.Value);

            if (claim == null) return RedirectToAction(nameof(Dashboard));

            return View(claim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadDocuments(int claimId, IFormFile? document)
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;

            var claim = _db.Claims.Include(c => c.Attachments)
                                  .FirstOrDefault(c => c.Id == claimId);
            if (claim == null) return RedirectToAction(nameof(Dashboard));

            if (document != null && document.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var unique = $"{Guid.NewGuid():N}_{Path.GetFileName(document.FileName)}";
                var path = Path.Combine(uploads, unique);
                using var fs = new FileStream(path, FileMode.Create);
                document.CopyTo(fs);

                claim.Attachments.Add(new MyAttachment
                {
                    FileName = document.FileName,
                    FilePath = "/uploads/" + unique,
                    FileSize = document.Length
                });

                _db.SaveChanges();
                TempData["Success"] = "Document uploaded successfully.";
            }

            return RedirectToAction(nameof(ViewClaims));
        }
    }
}
