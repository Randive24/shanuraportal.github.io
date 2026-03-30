using System.ComponentModel.DataAnnotations;

namespace ShanuraPortal.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(300)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? AddressLine1 { get; set; }

        [StringLength(500)]
        public string? AddressLine2 { get; set; }

        [StringLength(500)]
        public string? AddressLine3 { get; set; }
    }
}
