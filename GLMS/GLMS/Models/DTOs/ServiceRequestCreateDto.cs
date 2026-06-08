using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GLMS.Models.DTOs
{
    public class ServiceRequestCreateDto
    {
        [Required]
        [RegularExpression(@"^[A-Za-z\s\-']{2,100}$", ErrorMessage = "Invalid client name")]
        public string ClientName { get; set; }

        [Required]
        [RegularExpression(@"^[A-Za-z0-9\s]{3,50}$", ErrorMessage = "Invalid service type")]
        public string ServiceType { get; set; }

        [Required]
        [Range(0.01, 999999.99)]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Invalid currency code (e.g., USD, ZAR)")]
        public string Currency { get; set; }
    }
}
