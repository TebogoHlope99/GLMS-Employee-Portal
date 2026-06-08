using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models.Enums;

namespace GLMS.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("contract-summary")]
        public async Task<ActionResult> GetContractSummary()
        {
            var summary = await _context.Contracts
                .GroupBy(c => c.Status)
                .Select(g => new {
                    Status = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToListAsync();
            return Ok(summary);
        }

        [HttpGet("revenue")]
        public async Task<ActionResult> GetRevenue()
        {
            var totalRevenue = await _context.ServiceRequests.SumAsync(r => (decimal?)r.CostZAR) ?? 0;
            var averageValue = await _context.ServiceRequests.AverageAsync(r => (decimal?)r.CostZAR) ?? 0;
            var totalRequests = await _context.ServiceRequests.CountAsync();

            return Ok(new
            {
                TotalRevenue = totalRevenue,
                AverageValue = averageValue,
                TotalRequests = totalRequests
            });
        }

        [HttpGet("request-analytics")]
        public async Task<ActionResult> GetRequestAnalytics()
        {
            var totalRequests = await _context.ServiceRequests.CountAsync();
            var pendingRequests = await _context.ServiceRequests.CountAsync(r => r.Status == "Pending");
            var completedRequests = await _context.ServiceRequests.CountAsync(r => r.Status == "Completed");

            return Ok(new
            {
                TotalRequests = totalRequests,
                PendingRequests = pendingRequests,
                CompletedRequests = completedRequests,
                AvgProcessingDays = 2.5 // Calculate actual if you have completion dates
            });
        }
    }
}