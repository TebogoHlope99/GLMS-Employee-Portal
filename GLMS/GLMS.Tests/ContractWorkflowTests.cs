using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using GLMS.Models.Entities;
using GLMS.Models.Enums;

namespace GLMS.Tests
{
    public class ContractWorkflowTests
    {
        [Fact]
        public void ActiveContract_AllowsServiceRequestCreation()
        {
            // Arrange
            var contract = new Contract
            {
                Id = 1,
                Status = ContractStatus.Active
            };

            // Act
            var canCreate = contract.CanCreateServiceRequest();

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(canCreate, "Active contracts should allow service requests");
        }

        [Fact]
        public void ExpiredContract_PreventsServiceRequestCreation()
        {
            // Arrange
            var contract = new Contract
            {
                Id = 2,
                Status = ContractStatus.Expired
            };

            // Act
            var canCreate = contract.CanCreateServiceRequest();

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(canCreate, "Expired contracts should NOT allow service requests");
        }

        [Fact]
        public void OnHoldContract_PreventsServiceRequestCreation()
        {
            // Arrange
            var contract = new Contract
            {
                Id = 3,
                Status = ContractStatus.OnHold
            };

            // Act
            var canCreate = contract.CanCreateServiceRequest();

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(canCreate, "On Hold contracts should NOT allow service requests");
        }

        [Fact]
        public void DraftContract_PreventsServiceRequestCreation()
        {
            // Arrange
            var contract = new Contract
            {
                Id = 4,
                Status = ContractStatus.Draft
            };

            // Act
            var canCreate = contract.CanCreateServiceRequest();

            // Assert
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(canCreate, "Draft contracts should NOT allow service requests");
        }
    }
}
