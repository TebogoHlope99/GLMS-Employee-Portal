using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Data;
using GLMS.Models.Entities;
using GLMS.Models.Enums;
using GLMS.Services.Contracts;
using GLMS.Services.Observers;

namespace GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ContractFactoryResolver _factoryResolver;
        private readonly ContractStatusTracker _statusTracker;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ContractsController> _logger;

        public ContractsController(ApplicationDbContext context,
                                   ContractFactoryResolver factoryResolver,
                                   ContractStatusTracker statusTracker,
                                   IWebHostEnvironment webHostEnvironment,
                                   ILogger<ContractsController> logger)
        {
            _context = context;
            _factoryResolver = factoryResolver;
            _statusTracker = statusTracker;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Contracts
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var query = _context.Contracts.Include(c => c.Client).AsQueryable();

            // Apply filters using LINQ
            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            var contracts = await query.ToListAsync();

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Status = status;

            return View(contracts);
        }

        // GET: Contracts/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId,Title,StartDate,EndDate,ServiceLevel,Status")] Contract contract, IFormFile? SignedAgreement)
        {
            if (ModelState.IsValid)
            {
                var client = await _context.Clients.FindAsync(contract.ClientId);
                if (client == null)
                {
                    ModelState.AddModelError("ClientId", "Client not found");
                    ViewBag.Clients = await _context.Clients.ToListAsync();
                    return View(contract);
                }

                // File upload handling
                if (SignedAgreement != null && SignedAgreement.Length > 0)
                {
                    var isPdf = SignedAgreement.ContentType == "application/pdf" ||
                                Path.GetExtension(SignedAgreement.FileName).ToLower() == ".pdf";

                    if (!isPdf)
                    {
                        ModelState.AddModelError("SignedAgreement", "Only PDF files are allowed");
                        ViewBag.Clients = await _context.Clients.ToListAsync();
                        return View(contract);
                    }

                    // Generate unique filename
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}_{SignedAgreement.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await SignedAgreement.CopyToAsync(stream);
                    }

                    contract.SignedAgreementPath = $"/uploads/{uniqueFileName}";
                }

                // Use Factory Pattern to create contract
                var factory = _factoryResolver.Resolve(contract.Status);
                var newContract = factory.CreateContract(client, contract.Title, contract.StartDate,
                                                          contract.EndDate, contract.ServiceLevel);
                newContract.SignedAgreementPath = contract.SignedAgreementPath;

                _context.Contracts.Add(newContract);
                await _context.SaveChangesAsync();

                // Attach observers and track status
                var observers = HttpContext.RequestServices.GetServices<IContractObserver>();
                foreach (var observer in observers)
                {
                    _statusTracker.Attach(observer);
                }

                await _statusTracker.NotifyObservers(newContract, "None", newContract.Status.ToString());

                TempData["Success"] = "Contract created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View(contract);
        }

        // POST: Contracts/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
            {
                return NotFound();
            }

            var oldStatus = contract.Status.ToString();
            contract.Status = Enum.Parse<ContractStatus>(newStatus);
            await _context.SaveChangesAsync();

            // Notify observers of status change
            await _statusTracker.NotifyObservers(contract, oldStatus, newStatus);

            TempData["Success"] = $"Contract status updated from {oldStatus} to {newStatus}";
            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/DownloadFile/{id}
        public async Task<IActionResult> DownloadFile(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementPath))
            {
                return NotFound();
            }

            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, contract.SignedAgreementPath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found on server");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "application/pdf", Path.GetFileName(filePath));
        }
    }
}