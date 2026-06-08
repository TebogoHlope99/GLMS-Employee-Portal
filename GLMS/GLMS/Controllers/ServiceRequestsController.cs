using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models.Entities;
using GLMS.Models.Enums;
using GLMS.Services.Currency;

namespace GLMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrencyConversionStrategy _currencyStrategy;
        private readonly ILogger<LiveExchangeRateStrategy> _logger;

        public ServiceRequestsController(ApplicationDbContext context,
                                         ICurrencyConversionStrategy currencyStrategy)
        {
            _context = context;
            _currencyStrategy = currencyStrategy;
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create()
        {
            // Only show active contracts for service requests
            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();

            ViewBag.Contracts = activeContracts;
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContractId,Description,CostUSD")] ServiceRequest serviceRequest)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Invalid contract");
                ViewBag.Contracts = await GetActiveContracts();
                return View(serviceRequest);
            }

            // WORKFLOW VALIDATION: Check if contract can create service requests
            if (!contract.CanCreateServiceRequest())
            {
                ModelState.AddModelError("", $"Cannot create service request. Contract status is {contract.Status}. Only Active contracts are allowed.");
                ViewBag.Contracts = await GetActiveContracts();
                return View(serviceRequest);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Convert currency using Strategy Pattern with error handling
                    var costZAR = await _currencyStrategy.ConvertToZAR(serviceRequest.CostUSD);
                    serviceRequest.CostZAR = costZAR;
                    serviceRequest.CreatedAt = DateTime.UtcNow;
                    serviceRequest.Status = "Pending";

                    _context.ServiceRequests.Add(serviceRequest);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Service request created! Cost: ${serviceRequest.CostUSD:F2} USD = R{costZAR:F2} ZAR";
                    return RedirectToAction("Index", "Contracts");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Currency conversion failed");
                    ModelState.AddModelError("", $"Currency conversion temporarily unavailable. Please try again. Error: {ex.Message}");
                    ViewBag.Contracts = await GetActiveContracts();
                    return View(serviceRequest);
                }
            }

            ViewBag.Contracts = await GetActiveContracts();
            return View(serviceRequest);
        }

        private async Task<List<Contract>> GetActiveContracts()
        {
            return await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == ContractStatus.Active)
                .ToListAsync();
        }
    }
}