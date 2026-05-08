using System;
using System.Web.Mvc;
using System.Security.Cryptography;
using System.Text;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    public class AuthController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        public ActionResult GetStarted()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and password are required.");
                return View();
            }

            var user = _context.Users.Find(email);
            // Implement proper password verification here
            // For now, we're using simple comparison

            if (user != null && user.PasswordHash == HashPassword(password) && user.IsActive)
            {
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.FullName;
                Session["UserRole"] = user.Role.RoleName;
                Session["UserEmail"] = user.Email;

                if (user.Role.RoleName == "Teacher")
                    return RedirectToAction("Dashboard", "Teacher");
                else
                    return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View();
        }

        public ActionResult RegisterStudent()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterStudent(string firstName, string lastName, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View();
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email already registered.");
                return View();
            }

            var studentRole = _context.Roles.FirstOrDefault(r => r.RoleName == "Student");
            if (studentRole == null)
            {
                ModelState.AddModelError("", "Student role not found.");
                return View();
            }

            var newUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = HashPassword(password),
                RoleId = studentRole.RoleId,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            ViewBag.Message = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

        public ActionResult RegisterTeacher()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterTeacher(string firstName, string lastName, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View();
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Email already registered.");
                return View();
            }

            var teacherRole = _context.Roles.FirstOrDefault(r => r.RoleName == "Teacher");
            if (teacherRole == null)
            {
                ModelState.AddModelError("", "Teacher role not found.");
                return View();
            }

            var newUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = HashPassword(password),
                RoleId = teacherRole.RoleId,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            ViewBag.Message = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
