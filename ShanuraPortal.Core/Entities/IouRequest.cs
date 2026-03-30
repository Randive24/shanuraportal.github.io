using System;
using System.ComponentModel.DataAnnotations;

namespace ShanuraPortal.Core.Entities
{
    public class IouRequest
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? PettyCashNumber { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required, MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        public DateTime RequestedDate { get; set; } = DateTime.Today;

        [Required, MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime? SettlementDate { get; set; }
    }
}
