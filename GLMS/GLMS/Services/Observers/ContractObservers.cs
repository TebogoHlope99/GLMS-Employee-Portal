using Microsoft.AspNetCore.Mvc;
using GLMS.Models.Entities;

namespace GLMS.Services.Observers
{
    public class BillingNotifier : IContractObserver
    {
        private readonly ILogger<BillingNotifier> _logger;

        public BillingNotifier(ILogger<BillingNotifier> logger)
        {
            _logger = logger;
        }

        public string ObserverName => "Billing System";

        public Task Update(Contract contract, string oldStatus, string newStatus)
        {
            _logger.LogInformation($"[Billing] Contract {contract.Id} status changed from {oldStatus} to {newStatus}");
            // In production: call billing API or enqueue message
            return Task.CompletedTask;
        }
    }

    public class DispatchUpdater : IContractObserver
    {
        private readonly ILogger<DispatchUpdater> _logger;

        public DispatchUpdater(ILogger<DispatchUpdater> logger)
        {
            _logger = logger;
        }

        public string ObserverName => "Dispatch System";

        public Task Update(Contract contract, string oldStatus, string newStatus)
        {
            if (newStatus == "Expired")
            {
                _logger.LogWarning($"[Dispatch] Contract {contract.Id} has EXPIRED! Stop all dispatches.");
            }
            else if (newStatus == "Active")
            {
                _logger.LogInformation($"[Dispatch] Contract {contract.Id} is ACTIVE. Resume operations.");
            }
            return Task.CompletedTask;
        }
    }

    public class ComplianceLogger : IContractObserver
    {
        private readonly ILogger<ComplianceLogger> _logger;

        public ComplianceLogger(ILogger<ComplianceLogger> logger)
        {
            _logger = logger;
        }

        public string ObserverName => "Compliance Audit";

        public Task Update(Contract contract, string oldStatus, string newStatus)
        {
            var auditMessage = $"[COMPLIANCE AUDIT] Contract {contract.Id}: Status {oldStatus} → {newStatus} | Client: {contract.Client?.Name} | Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
            _logger.LogInformation(auditMessage);

            // In production: write to audit log database
            return Task.CompletedTask;
        }
    }
}
