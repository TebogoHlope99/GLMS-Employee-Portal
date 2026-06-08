using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GLMS.Models.Entities;
using GLMS.Models.Enums;
using BCrypt.Net;

namespace GLMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Client → Contract (One-to-Many)
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Contracts)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contract → ServiceRequest (One-to-Many)
            modelBuilder.Entity<ServiceRequest>()
                .HasOne(sr => sr.Contract)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(sr => sr.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure decimal precision
            modelBuilder.Entity<ServiceRequest>()
                .Property(sr => sr.CostUSD)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ServiceRequest>()
                .Property(sr => sr.CostZAR)
                .HasPrecision(18, 2);


            // ========== SEED DATA ==========

            // Seed 5 Clients
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, Name = "Global Shipping Solutions", Email = "contact@globalshipping.com", Phone = "+27 11 123 4567", Address = "123 Main Street, Johannesburg, 2000", Region = "Africa" },
                new Client { Id = 2, Name = "Atlantic Logistics Group", Email = "info@atlanticlogistics.com", Phone = "+44 20 1234 5678", Address = "45 Commerce Road, London, EC1A 1BB", Region = "Europe" },
                new Client { Id = 3, Name = "Pacific Cargo Express", Email = "operations@pacificcargo.com", Phone = "+61 2 9123 4567", Address = "78 Harbour Drive, Sydney, NSW 2000", Region = "Asia Pacific" },
                new Client { Id = 4, Name = "Continental Freight Services", Email = "dispatch@continentalfreight.com", Phone = "+1 212 555 0123", Address = "1010 Logistics Avenue, New York, NY 10001", Region = "North America" },
                new Client { Id = 5, Name = "Southern Cross Trading", Email = "admin@southerncross.com", Phone = "+27 21 555 9876", Address = "15 Dock Road, Cape Town, 8001", Region = "Africa" }
            );

            // Seed 5 Contracts
            modelBuilder.Entity<Contract>().HasData(
                new Contract
                {
                    Id = 1,
                    ClientId = 1,
                    Title = "Standard Logistics Agreement 2025",
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    Status = ContractStatus.Active,
                    ServiceLevel = "Premium",
                    SignedAgreementPath = "/uploads/sample_contract_1.pdf"
                },
                new Contract
                {
                    Id = 2,
                    ClientId = 2,
                    Title = "International Shipping Framework",
                    StartDate = new DateTime(2024, 6, 1),
                    EndDate = new DateTime(2025, 5, 31),
                    Status = ContractStatus.Active,
                    ServiceLevel = "Standard",
                    SignedAgreementPath = "/uploads/sample_contract_2.pdf"
                },
                new Contract
                {
                    Id = 3,
                    ClientId = 3,
                    Title = "Express Cargo Agreement",
                    StartDate = new DateTime(2024, 3, 15),
                    EndDate = new DateTime(2025, 3, 14),
                    Status = ContractStatus.Active,
                    ServiceLevel = "Express",
                    SignedAgreementPath = null
                },
                new Contract
                {
                    Id = 4,
                    ClientId = 4,
                    Title = "Bulk Freight Contract",
                    StartDate = new DateTime(2023, 1, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    Status = ContractStatus.Expired,
                    ServiceLevel = "Bulk",
                    SignedAgreementPath = "/uploads/sample_contract_4.pdf"
                },
                new Contract
                {
                    Id = 5,
                    ClientId = 5,
                    Title = "Regional Distribution Agreement",
                    StartDate = new DateTime(2025, 2, 1),
                    EndDate = new DateTime(2025, 8, 31),
                    Status = ContractStatus.Draft,
                    ServiceLevel = "Standard",
                    SignedAgreementPath = null
                }
            );

            // Seed 5 Service Requests
            modelBuilder.Entity<ServiceRequest>().HasData(
                new ServiceRequest
                {
                    Id = 1,
                    ContractId = 1,
                    Description = "Shipment of 500 units of electronics from Shanghai to Johannesburg",
                    CostUSD = 12500.00m,
                    CostZAR = 231250.00m,
                    CreatedAt = new DateTime(2025, 3, 15, 10, 30, 0),
                    Status = "Completed"
                },
                new ServiceRequest
                {
                    Id = 2,
                    ContractId = 2,
                    Description = "Container shipment of textiles from Mumbai to London",
                    CostUSD = 8750.00m,
                    CostZAR = 161875.00m,
                    CreatedAt = new DateTime(2025, 4, 1, 14, 45, 0),
                    Status = "Completed"
                },
                new ServiceRequest
                {
                    Id = 3,
                    ContractId = 1,
                    Description = "Urgent air freight of medical supplies to Nairobi",
                    CostUSD = 23400.00m,
                    CostZAR = 432900.00m,
                    CreatedAt = new DateTime(2025, 4, 10, 9, 15, 0),
                    Status = "Pending"
                },
                new ServiceRequest
                {
                    Id = 4,
                    ContractId = 3,
                    Description = "Express delivery of automotive parts to Sydney warehouse",
                    CostUSD = 5600.00m,
                    CostZAR = 103600.00m,
                    CreatedAt = new DateTime(2025, 4, 12, 11, 0, 0),
                    Status = "Pending"
                },
                new ServiceRequest
                {
                    Id = 5,
                    ContractId = 2,
                    Description = "Routine cargo shipment: furniture and home goods",
                    CostUSD = 4300.00m,
                    CostZAR = 79550.00m,
                    CreatedAt = new DateTime(2025, 4, 5, 8, 20, 0),
                    Status = "Completed"
                }
            );

            // Seed employee data
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    Username = "emp_verifier",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Logistics@VerifY2025!", 12),
                    Role = "Verifier",
                    CreatedAt = DateTime.UtcNow
                },
                new Employee
                {
                    Id = 2,
                    Username = "emp_approver",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Logistics@ApproV2025!", 12),
                    Role = "Approver",
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Reset ID sequences to continue after seeded data
            modelBuilder.Entity<Client>().Property(c => c.Id).UseIdentityColumn();
            modelBuilder.Entity<Contract>().Property(c => c.Id).UseIdentityColumn();
            modelBuilder.Entity<ServiceRequest>().Property(sr => sr.Id).UseIdentityColumn();
        }
    }
}
