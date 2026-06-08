using Microsoft.AspNetCore.Mvc;
using GLMS.Models.Entities;
using GLMS.Models.Enums;

namespace GLMS.Services.Contracts
{
    public class DraftContractFactory : IContractFactory
    {
        public Contract CreateContract(Client client, string title, DateTime startDate,
                                        DateTime endDate, string serviceLevel)
        {
            return new Contract
            {
                Client = client,
                ClientId = client.Id,
                Title = title,
                StartDate = startDate,
                EndDate = endDate,
                ServiceLevel = serviceLevel,
                Status = ContractStatus.Draft
            };
        }

        public bool CanHandle(ContractStatus status) => status == ContractStatus.Draft;
    }

    public class ActiveContractFactory : IContractFactory
    {
        public Contract CreateContract(Client client, string title, DateTime startDate,
                                        DateTime endDate, string serviceLevel)
        {
            // Active contracts require validation
            if (startDate > endDate)
                throw new ArgumentException("Start date must be before end date");

            if (startDate < DateTime.UtcNow)
                throw new ArgumentException("Start date cannot be in the past for active contracts");

            return new Contract
            {
                Client = client,
                ClientId = client.Id,
                Title = title,
                StartDate = startDate,
                EndDate = endDate,
                ServiceLevel = serviceLevel,
                Status = ContractStatus.Active
            };
        }

        public bool CanHandle(ContractStatus status) => status == ContractStatus.Active;
    }

    public class ExpiredContractFactory : IContractFactory
    {
        public Contract CreateContract(Client client, string title, DateTime startDate,
                                        DateTime endDate, string serviceLevel)
        {
            if (endDate > DateTime.UtcNow)
                throw new ArgumentException("Expired contracts must have end date in the past");

            return new Contract
            {
                Client = client,
                ClientId = client.Id,
                Title = title,
                StartDate = startDate,
                EndDate = endDate,
                ServiceLevel = serviceLevel,
                Status = ContractStatus.Expired
            };
        }

        public bool CanHandle(ContractStatus status) => status == ContractStatus.Expired;
    }

    public class ContractFactoryResolver
    {
        private readonly List<IContractFactory> _factories;

        public ContractFactoryResolver()
        {
            _factories = new List<IContractFactory>
            {
                new DraftContractFactory(),
                new ActiveContractFactory(),
                new ExpiredContractFactory()
            };
        }

        public IContractFactory Resolve(ContractStatus status)
        {
            var factory = _factories.FirstOrDefault(f => f.CanHandle(status));
            if (factory == null)
                throw new ArgumentException($"No factory found for status: {status}");
            return factory;
        }
    }
}
