using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using BCrypt.Net;
using GLMS.Data;
using GLMS.Models.Entities;

namespace GLMS.Controllers
{
    [Route("employee")]
    public class EmployeeAuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeAuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /employee/login
        [HttpGet("login")]
        public IActionResult Login()
        {
            // Redirect if already logged in
            if (User.Identity != null && User.Identity.IsAuthenticated && User.HasClaim(c => c.Type == "EmployeeId"))
            {
                return RedirectToAction("Dashboard", "Employee");
            }

            return View();
        }

        // POST: /employee/login (NO REGISTRATION!)
        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var employee = await _context.Employees
                 .FirstOrDefaultAsync(e => e.Username == username);

            if (employee == null || !BCrypt.Net.BCrypt.Verify(password, employee.PasswordHash))
            {
                TempData["Error"] = "Invalid username or password";
                return View();
            }

            // Create claims for employee
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, employee.Username),
                new Claim(ClaimTypes.Role, employee.Role),
                new Claim("EmployeeId", employee.Id.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTime.UtcNow.AddHours(8) });

            return RedirectToAction("Dashboard", "Employee");
        }

        // POST: /employee/logout
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
