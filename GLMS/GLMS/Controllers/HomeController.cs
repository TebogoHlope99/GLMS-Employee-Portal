using GLMS.Data;
using GLMS.Models;
using GLMS.Models.Entities;
using GLMS.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace GLMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get counts for dashboard cards
            var activeContracts = await _context.Contracts.CountAsync(c => c.Status == ContractStatus.Active);
            var pendingRequests = await _context.ServiceRequests.CountAsync(sr => sr.Status == "Pending");
            var totalClients = await _context.Clients.CountAsync();
            var totalRevenueZAR = await _context.ServiceRequests.SumAsync(sr => sr.CostZAR);

            // Get recent contracts (last 5)
            var recentContracts = await _context.Contracts
                .Include(c => c.Client)
                .OrderByDescending(c => c.StartDate)
                .Take(5)
                .ToListAsync();

            // Get recent service requests (last 5)
            var recentRequests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                    .ThenInclude(c => c.Client)
                .OrderByDescending(sr => sr.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.ActiveContracts = activeContracts;
            ViewBag.PendingRequests = pendingRequests;
            ViewBag.TotalClients = totalClients;
            ViewBag.TotalRevenueZAR = totalRevenueZAR;
            ViewBag.RecentContracts = recentContracts;
            ViewBag.RecentRequests = recentRequests;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
