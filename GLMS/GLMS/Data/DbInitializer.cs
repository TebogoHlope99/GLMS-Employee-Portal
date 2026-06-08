
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using GLMS.Models.Entities;
using GLMS.Data;

namespace GLMS.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed employees - STATIC, NO REGISTRATION
            if (!context.Employees.Any())
            {
                var employees = new Employee[]
                {
                    new Employee {
                        Username = "emp_verifier",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Logistics@VerifY2025!", 12),
                        Role = "Verifier",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Employee {
                        Username = "emp_approver",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Logistics@ApproV2025!", 12),
                        Role = "Approver",
                        CreatedAt = DateTime.UtcNow
                    }
                };
                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }
    }
}
