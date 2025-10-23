using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using Microsoft.EntityFrameworkCore;
using MyClaim = claimcontract.Models.Claim;
using MyAttachment = claimcontract.Models.Attachment;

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
        public IActionResult SubmitClaim() => AuthRedirectIfNotLecturer() ?? View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitClaim(int month, int year, decimal hoursWorked, decimal hourlyRate, IFormFile? document)
        {
            var check = AuthRedirectIfNotLecturer();
            if (check != null) return check;

            var claim = new MyClaim
            {
                LecturerId = HttpContext.Session.GetInt32(SessionUserId) ?? 0,
                Month = month,
                Year = year,
                TotalHours = hoursWorked,
                HourlyRate = hourlyRate,
                TotalAmount = hoursWorked * hourlyRate,
                Status = "Submitted"
            };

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
            }

            _db.Claims.Add(claim);
            _db.SaveChanges();
            TempData["Success"] = "Claim submitted successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        // ------------------ New Actions ------------------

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
