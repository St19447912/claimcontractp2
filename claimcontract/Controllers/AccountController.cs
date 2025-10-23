using Microsoft.AspNetCore.Mvc;
using claimcontract.Data;
using claimcontract.Models;

namespace claimcontract.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionUserId = "_UserId";
        private const string SessionUserRole = "_UserRole";
        private const string SessionUserName = "_UserName";

        public AccountController(ApplicationDbContext db) { _db = db; }

        // Default login page (main cards)
        public IActionResult Login() => View();

        // Role-based login view (shared)
        [HttpGet]
        public IActionResult RoleLogin(string role)
        {
            ViewBag.Role = role;
            ViewBag.Username = role.ToLower() + "1";
            ViewBag.Password = "1234";
            return View();
        }

        // Individual role login actions
        [HttpGet]
        public IActionResult LecturerLogin()
        {
            ViewBag.Role = "Lecturer";
            ViewBag.Username = "lecturer1";
            ViewBag.Password = "1234";
            return View("RoleLogin");
        }

        [HttpGet]
        public IActionResult CoordinatorLogin()
        {
            ViewBag.Role = "Coordinator";
            ViewBag.Username = "coord1";
            ViewBag.Password = "1234";
            return View("RoleLogin");
        }

        [HttpGet]
        public IActionResult ManagerLogin()
        {
            ViewBag.Role = "Manager";
            ViewBag.Username = "manager1";
            ViewBag.Password = "1234";
            return View("RoleLogin");
        }

        // Authenticate POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Authenticate(string username, string password, string role)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.Password == password && u.Role == role);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials.");
                ViewBag.Username = username;
                ViewBag.Role = role;
                return View("RoleLogin");
            }

            HttpContext.Session.SetInt32(SessionUserId, user.Id);
            HttpContext.Session.SetString(SessionUserRole, user.Role);
            HttpContext.Session.SetString(SessionUserName, user.Name);

            return user.Role switch
            {
                "Lecturer" => RedirectToAction("Dashboard", "Lecturer"),
                "Coordinator" => RedirectToAction("Dashboard", "Coordinator"),
                "Manager" => RedirectToAction("Dashboard", "Manager"),
                _ => RedirectToAction("Login")
            };
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
