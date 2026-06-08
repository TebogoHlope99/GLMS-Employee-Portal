using Microsoft.AspNetCore.Mvc;
using GLMS.Models.Entities;
using GLMS.Models.Enums;

namespace GLMS.Services.Contracts
{
    public interface IContractFactory
    {
        Contract CreateContract(Client client, string title, DateTime startDate,
                                DateTime endDate, string serviceLevel);
        bool CanHandle(ContractStatus status);
    }
}
