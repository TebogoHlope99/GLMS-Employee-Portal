using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models.Entities;
using GLMS.Models.Enums;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GLMS.Controllers.Api
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/dashboard/active-contracts-count
        [HttpGet("active-contracts-count")]
        public async Task<ActionResult<int>> GetActiveContractsCount()
        {
            var count = await _context.Contracts
                .CountAsync(c => c.Status == ContractStatus.Active);
            return Ok(count);
        }

        // GET: api/dashboard/pending-requests-count
        [HttpGet("pending-requests-count")]
        public async Task<ActionResult<int>> GetPendingRequestsCount()
        {
            var count = await _context.ServiceRequests
                .CountAsync(sr => sr.Status == "Pending");
            return Ok(count);
        }

        // GET: api/dashboard/clients-count
        [HttpGet("clients-count")]
        public async Task<ActionResult<int>> GetClientsCount()
        {
            var count = await _context.Clients.CountAsync();
            return Ok(count);
        }

        // GET: api/dashboard/total-revenue
        [HttpGet("total-revenue")]
        public async Task<ActionResult<decimal>> GetTotalRevenue()
        {
            var total = await _context.ServiceRequests
                .SumAsync(sr => (decimal?)sr.CostZAR) ?? 0;
            return Ok(total);
        }

        // GET: api/dashboard/recent-contracts?count=5
        [HttpGet("recent-contracts")]
        public async Task<ActionResult<List<RecentContractDto>>> GetRecentContracts(int count = 5)
        {
            var contracts = await _context.Contracts
                .Include(c => c.Client)
                .OrderByDescending(c => c.StartDate)
                .Take(count)
                .Select(c => new RecentContractDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    ClientName = c.Client != null ? c.Client.Name : "N/A",
                    Status = c.Status.ToString(),
                    EndDate = c.EndDate
                })
                .ToListAsync();

            return Ok(contracts);
        }

        // GET: api/dashboard/recent-requests?count=5
        [HttpGet("recent-requests")]
        public async Task<ActionResult<List<RecentServiceRequestDto>>> GetRecentServiceRequests(int count = 5)
        {
            var requests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                    .ThenInclude(c => c.Client)
                .OrderByDescending(sr => sr.CreatedAt)
                .Take(count)
                .Select(sr => new RecentServiceRequestDto
                {
                    Id = sr.Id,
                    Description = sr.Description,
                    CostZAR = sr.CostZAR,
                    Status = sr.Status,
                    CreatedAt = sr.CreatedAt,
                    ClientName = sr.Contract != null && sr.Contract.Client != null ? sr.Contract.Client.Name : "N/A"
                })
                .ToListAsync();

            return Ok(requests);
        }
    }

    // DTOs for API responses
    public class RecentContractDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
    }

    public class RecentServiceRequestDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostZAR { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string ClientName { get; set; } = string.Empty;
    }
}