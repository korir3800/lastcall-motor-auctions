// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using LastCallMotorAuctions.Models;
using LastCallMotorAuctions.Data;
using System.Security.Cryptography;
using System.Text;

namespace LastCallMotorAuctions.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Register
        public IActionResult Register()
        {
            // Redirect if already logged in
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user, string password, string confirmPassword)
        {
            // Check if passwords match
            if (password != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Passwords do not match");
                return View(user);
            }

            // Check if username already exists
            if (_context.Users.Any(u => u.Username == user.Username))
            {
                ModelState.AddModelError("Username", "Username is already taken");
                return View(user);
            }

            // Check if email already exists
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email is already registered");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                // Hash password
                user.PasswordHash = HashPassword(password);
                user.RegistrationDate = DateTime.Now;
                user.AccountStatus = "Active";

                // Default user type if not specified
                if (string.IsNullOrEmpty(user.UserType))
                {
                    user.UserType = "Buyer";
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                // Set session
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("UserType", user.UserType);
                HttpContext.Session.SetString("UserEmail", user.Email);

                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }

        // GET: /Auth/Login
        public IActionResult Login()
        {
            // Redirect if already logged in
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string loginInput, string password)
        {
            // Find user by username or email
            var user = _context.Users.FirstOrDefault(u =>
                u.Username == loginInput || u.Email == loginInput);

            if (user == null || !VerifyPassword(password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password");
                return View();
            }

            // Check account status
            if (user.AccountStatus != "Active")
            {
                ModelState.AddModelError(string.Empty, "Account is " + user.AccountStatus);
                return View();
            }

            // Update last login
            user.LastLogin = DateTime.Now;
            _context.SaveChanges();

            // Set session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserType", user.UserType);
            HttpContext.Session.SetString("UserEmail", user.Email);

            // Redirect based on user type
            if (user.UserType == "Seller" || user.UserType == "Both")
            {
                return RedirectToAction("Dashboard", "Seller");
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Auth/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: /Auth/Profile
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = _context.Users.Find(userId);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            return View(user);
        }

        // Helper method to hash password
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        // Helper method to verify password
        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
    }
}