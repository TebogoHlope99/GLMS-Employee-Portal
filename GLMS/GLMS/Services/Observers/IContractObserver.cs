using Microsoft.AspNetCore.Mvc;
using GLMS.Models.Entities;

namespace GLMS.Services.Observers
{
    public interface IContractObserver
    {
        Task Update(Contract contract, string oldStatus, string newStatus);
        string ObserverName { get; }
    }
}
