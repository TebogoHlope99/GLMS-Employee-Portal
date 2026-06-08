using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GLMS.Data;
using GLMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Controllers
{
    [Authorize(Roles = "Verifier,Approver")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var pendingRequests = await _context.ServiceRequests
                .Where(sr => sr.Status == "Pending")
                .Include(sr => sr.Contract)
                    .ThenInclude(c => c.Client)
                .OrderBy(sr => sr.CreatedAt)
                .ToListAsync();

            return View(pendingRequests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(int id)
        {
            Console.WriteLine($"Verify called for ID: {id}");

            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null)
            {
                TempData["Error"] = $"Service request #{id} not found";
                return RedirectToAction("Dashboard");
            }

            Console.WriteLine($"Found request: ID={request.Id}, Current Status={request.Status}");

            request.Status = "Verified";
            request.VerifiedAt = DateTime.UtcNow;
            request.VerifiedBy = User.Identity?.Name ?? "Employee";

            await _context.SaveChangesAsync();

            Console.WriteLine($"Request {id} updated to Verified");

            // Return JSON for AJAX requests, or redirect for form posts
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = $"Request #{id} verified successfully!" });
            }

            TempData["Success"] = $"Service request #{id} verified successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> SubmitToProvider([FromBody] int[] requestIds)
        {
            Console.WriteLine($"SubmitToProvider called with IDs: {string.Join(",", requestIds)}");

            if (requestIds == null || requestIds.Length == 0)
            {
                return Json(new { success = false, message = "No requests to submit" });
            }

            var updatedCount = 0;

            foreach (var id in requestIds)
            {
                var request = await _context.ServiceRequests.FindAsync(id);
                if (request != null && request.Status == "Verified")
                {
                    request.Status = "Submitted";
                    request.SubmittedAt = DateTime.UtcNow;
                    updatedCount++;
                    Console.WriteLine($"Request {id} updated to Submitted");
                }
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Submitted {updatedCount} requests to logistics provider successfully" });
        }
    }
}