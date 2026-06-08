using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GLMS.Models.Entities
{
    public enum ServiceRequestStatus
    {
        Pending = 0,
        Verified = 1,
        Submitted = 2,
        Completed = 3,
        Cancelled = 4
    }
    public class ServiceRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal CostUSD { get; set; }

        [Required]
        public decimal CostZAR { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        // NEW: Employee verification fields for Task 3
        public DateTime? VerifiedAt { get; set; }

        [MaxLength(100)]
        public string? VerifiedBy { get; set; }

        public DateTime? SubmittedAt { get; set; }

        // Navigation property
        public Contract? Contract { get; set; }
    }
}
