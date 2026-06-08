using GLMS.Data;
using GLMS.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Services.Observers
{
    public class ContractStatusTracker
    {
        private readonly List<IContractObserver> _observers = new();

        public void Attach(IContractObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void Detach(IContractObserver observer)
        {
            _observers.Remove(observer);
        }

        public async Task NotifyObservers(Contract contract, string oldStatus, string newStatus)
        {
            var tasks = _observers.Select(observer => observer.Update(contract, oldStatus, newStatus));
            await Task.WhenAll(tasks);
        }

        public async Task UpdateContractStatus(Contract contract, string newStatus,
                                                ApplicationDbContext context,
                                                ContractStatusTracker tracker)
        {
            var oldStatus = contract.Status.ToString();

            // Change the status
            contract.Status = Enum.Parse<Models.Enums.ContractStatus>(newStatus);
            await context.SaveChangesAsync();

            // Notify all observers
            await tracker.NotifyObservers(contract, oldStatus, newStatus);
        }
    }
}
